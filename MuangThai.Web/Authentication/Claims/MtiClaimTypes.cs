namespace MuangThai.Web.Authentication.Claims;

/// <summary>ชนิด claim ที่แทนค่า Session เดิม (MemID/UserID/UserType ...)</summary>
public static class MtiClaimTypes
{
    // Member / Agent
    public const string MemID = "MemID";
    public const string MemEmail = "MemEmail";
    public const string MemName = "MemName";
    public const string FullName = "FullName";
    public const string AgentID = "AgentID";
    public const string AgentRefCode = "AgentRefCode";
    public const string EmployeeCode = "EmployeeCode";
    public const string EmployeeName = "EmployeeName";
    public const string UserType = "UserType";
    public const string UserStatus = "UserStatus";
    public const string SaleGroupCode = "SaleGroupCode";
    public const string RCCodeBranch = "RCCodeBranch";
    public const string AgentGroupName = "AgentGroupName";
    // Admin
    public const string UserID = "UserID";
    public const string AdminFullName = "AdminFullName";

    public static readonly string[] AdminKeys = [UserID, AdminFullName];
}
