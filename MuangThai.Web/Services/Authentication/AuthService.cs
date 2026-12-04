using log4net;
using MuangThai.Web.Data;
using MuangThai.Web.Models.AppClass;

namespace MuangThai.Web.Services.Authentication;

public interface IAuthService
{
    /// <summary>ตรวจรหัสตัวแทน/สมาชิก แล้วพักข้อมูลตัวตนไว้ (cookie ออกก่อน response ส่ง)</summary>
    (bool Action, string Message) LoginMember(string email, string password);
    /// <summary>ตรวจรหัสผู้ดูแลเว็บไซต์</summary>
    (bool Action, string Message) LoginAdmin(string username, string password);
}

/// <summary>ตรรกะล็อกอินเดิม (MemberController.Login_Submit / WebAdminController.Login_Submit) ย้ายมาไว้ที่นี่โดยไม่เปลี่ยนกติกา</summary>
public sealed class AuthService : IAuthService
{
    private static readonly ILog log = LogManager.GetLogger(typeof(AuthService));
    private readonly IConfiguration _config;
    private readonly IHostEnvironment _env;
    private readonly IHttpContextAccessor _http;
    public AuthService(IConfiguration config, IHostEnvironment env, IHttpContextAccessor http) { _config = config; _env = env; _http = http; }

    /// <summary>
    /// โหมดดูข้อมูลสำหรับเครื่องนักพัฒนาเท่านั้น: บัญชีใน Dev:ViewAllUsers (เช่น admin ที่ไม่มีตัวแทน) ได้สิทธิ์ดูทั้งหมด (UserStatus = 1)
    /// เพื่อเปิดดูใบคำขอ/ใบเสนอราคาที่มีอยู่แล้วใน KS — ไม่แก้ข้อมูลในฐานข้อมูล
    /// ใช้ได้เฉพาะ environment Development/Remote และคำขอที่มาจาก localhost โดยตรง (ไม่ผ่าน tunnel/โดเมนอื่น)
    /// </summary>
    private bool IsLocalViewAll(string userName)
    {
        if (!(_env.IsDevelopment() || _env.IsEnvironment("Remote"))) return false;
        var host = _http.HttpContext?.Request.Host.Host ?? "";
        if (host is not ("localhost" or "127.0.0.1" or "::1" or "[::1]")) return false;
        var users = _config.GetSection("Dev:ViewAllUsers").Get<string[]>() ?? [];
        return users.Contains(userName, StringComparer.OrdinalIgnoreCase);
    }

        public (bool Action, string Message) LoginMember(string email, string password)
        {
            bool action = true;
            string message = "";

            try
            {
                // --
                using var db = MtiDb.Create();

                // เดิมเป็น left join หลายชั้นใน LINQ to SQL; EF Core materialize แถวที่ไม่มี Agent ไม่ได้ จึงแยกเป็นคิวรีย่อยแบบ null-safe
                var data = db.AuthenUsers.Where(c => c.UserName == email && c.Password == password).ToList().Select(c =>
                {
                    var lj = db.Agents.Where(g1 => g1.AgentID == c.AgentID)
                        .Select(g1 => new { g1.AgentID, g1.EmployeeCode, g1.EmployeeName, g1.AgentGroupID, g1.PermitExpireDate, g1.Email, g1.BankStructure })
                        .FirstOrDefault();
                    var grp = lj == null ? null : db.AgentGroups.Where(g2 => g2.AgentGroupID == lj.AgentGroupID)
                        .Select(g2 => new { g2.AgentRefCode, g2.RCCodeBranch }).FirstOrDefault();
                    return new
                    {
                        c.UserID,
                        Email = lj?.Email ?? "",
                        // ชื่อจากตัวแทน (Agent) แบบเดิม ถ้าผู้ใช้ไม่มีตัวแทน (เช่น admin, AgentID = 0) ใช้ชื่อในบัญชีผู้ใช้แทน ไม่ให้ "ผู้ใช้งาน :" ว่าง
                        FullName = !string.IsNullOrEmpty(lj?.EmployeeName) ? lj!.EmployeeName : (c.FullName ?? ""),
                        c.AgentID,
                        RCCodeBranch = grp?.RCCodeBranch ?? "",
                        AgentRefCode = grp?.AgentRefCode ?? "",
                        EmployeeCode = lj?.EmployeeCode ?? "",
                        EmployeeName = lj?.EmployeeName ?? "",
                        AgentGroupID = lj != null ? lj.AgentGroupID : 0,
                        c.UserType,
                        c.UserStatus,
                        PermitExpireDate = lj?.PermitExpireDate,
                        BankStructure = lj != null ? (lj.BankStructure ?? "") : ""
                    };
                }).ToList();

                if (data.Count() > 0)
                {
                    foreach (var item in data)
                    {
                        if ((item.PermitExpireDate == null || item.PermitExpireDate < DateTime.Today) && item.UserType != 'A')
                        {
                            action = false;
                            message = "วันที่ใบอนุญาตของคุณหมดอายุแล้ว";
                        }
                        else
                        {
                            AppConfig.SetMemID(item.UserID);
                            AppConfig.SetMemEmail(item.Email);
                            AppConfig.SetMemName(item.FullName);
                            AppConfig.SetFullName(item.FullName);
                            AppConfig.SetAgentID(item.AgentID);
                            AppConfig.SetAgentRefCode(item.AgentRefCode);
                            AppConfig.SetEmployeeCode(item.EmployeeCode);
                            AppConfig.SetEmployeeName(item.EmployeeName);
                            AppConfig.SetUserType(item.UserType);
                            AppConfig.SetUserStatus(IsLocalViewAll(email) ? '1' : item.UserStatus);

                            // SaleGroupCode จาก BankStructure ตำแหน่ง 8-10 (1-based)
                            string saleGroupCode = "";
                            if (!string.IsNullOrEmpty(item.BankStructure) && item.BankStructure.Length >= 10)
                                saleGroupCode = item.BankStructure.Substring(7, 3);
                            AppConfig.SetSaleGroupCode(saleGroupCode);

                            if (item.AgentGroupID > 0)
                            {
                                var agentGroups = (from c in db.AgentGroups where c.AgentGroupID == item.AgentGroupID select new { c.RCCodeBranch, c.AgentGroupName }).FirstOrDefault();
                                AppConfig.SetRCCodeBranch(agentGroups.RCCodeBranch ?? "");
                                AppConfig.SetAgentGroupName(agentGroups.AgentGroupName ?? "");
                            }
                            else
                            {
                                AppConfig.SetRCCodeBranch("");
                                AppConfig.SetAgentGroupName("");
                            }
                        }

                    }
                }
                else
                {
                    action = false;
                    message = "รหัสผู้ใช้หรือรหัสผ่านไม่ถูกต้อง";
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                action = false;
                message = ex.Message;
            }

            return (action, message);
        }

        public (bool Action, string Message) LoginAdmin(string username, string password)
        {
            bool action = true;
            string message = "";

            try
            {
                using var db = MtiDb.Create();

                var userList = from rm in db.AuthenRoleMenus
                               join mn in db.AuthenMenus on rm.MenuID equals mn.MenuID
                               join ru in db.AuthenRoleUsers on rm.RoleID equals ru.RoleID
                               where mn.MenuCode == "MN05"
                               select new { ru.UserID };

                var q = from c in db.AuthenUsers
                        where c.UserName == username && c.Password == password &&
                        (c.UserType == 'A' || (c.BrokerID == AppConfig.BrokerID && c.UserType != 'A' && userList.Where(u => u.UserID == c.UserID).Count() > 0))
                        select new { c.UserID, c.FullName };

                // --
                if (q.Count() > 0)
                {
                    foreach (var item in q)
                    {
                        AppConfig.SetUserID(item.UserID);
                        AppConfig.SetAdminFullName(item.FullName);
                    }
                }
                else
                {
                    action = false;
                    message = "err1";
                }
            }
            catch (Exception e)
            {
                action = false;
                message = e.Message;
            }


            return (action, message);
        }
}
