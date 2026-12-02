using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using log4net;
using MuangThai.Web.Models.AppClass;
using Newtonsoft.Json.Linq;

namespace MuangThai.Web.Controllers
{
    public class MigrationController : LegacyController
    {
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const string MigrationSessionKey = "MigrationAuthorized";

        [HttpGet]
        public ActionResult Index()
        {
            if (IsAuthorized())
            {
                return RedirectToAction("Dashboard");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string password)
        {
            if (string.IsNullOrEmpty(AppConfig.MigrationPassword))
            {
                ModelState.AddModelError(string.Empty, "ยังไม่ได้ตั้งรหัสผ่าน Migration ในระบบ (MigrationPassword ใน Web.config).");
                return View();
            }

            if (string.Equals(password, AppConfig.MigrationPassword, StringComparison.Ordinal))
            {
                Session[MigrationSessionKey] = true;
                return RedirectToAction("Dashboard");
            }

            ModelState.AddModelError(string.Empty, "รหัสผ่านไม่ถูกต้อง");
            return View();
        }

        /// <summary>
        /// API สำหรับ Angular: ตรวจรหัสผ่านและตั้ง session ถ้าถูกต้อง
        /// </summary>
        [HttpPost]
        public JsonResult ValidatePassword()
        {
            string password = null;
            try
            {
                using (var reader = new StreamReader(Request.Body))
                {
                    var body = reader.ReadToEnd();
                    if (!string.IsNullOrEmpty(body))
                    {
                        var obj = JObject.Parse(body);
                        password = obj["password"]?.Value<string>();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Warn("Migration ValidatePassword: parse request body failed.", ex);
            }

            if (string.IsNullOrEmpty(AppConfig.MigrationPassword))
            {
                return Json(new { success = false, message = "ยังไม่ได้ตั้งรหัสผ่าน Migration ในระบบ (MigrationPassword ใน Web.config)" });
            }

            if (string.Equals(password ?? string.Empty, AppConfig.MigrationPassword, StringComparison.Ordinal))
            {
                Session[MigrationSessionKey] = true;
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "รหัสผ่านไม่ถูกต้อง" });
        }

        [HttpGet]
        public ActionResult Dashboard()
        {
            if (!IsAuthorized())
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        /// <summary>
        /// รัน migration scripts ที่ยังไม่เคยรัน (ต้อง login Migration แล้ว)
        /// </summary>
        [HttpPost]
        public JsonResult RunMigrations()
        {
            if (!IsAuthorized())
            {
                return Json(new { success = false, message = "กรุณาเข้าสู่ระบบ Migration ก่อน" });
            }

            var result = RunPendingMigrations();
            return Json(new
            {
                success = result.Success,
                message = result.Success ? null : result.LastError,
                applied = result.Applied,
                errors = result.Errors
            });
        }

        private MigrationRunResult RunPendingMigrations()
        {
            var result = new MigrationRunResult();
            string connectionString = null;
            try
            {
                var conn = AppHttp.Config.GetConnectionString("MuangThaiDemoConnectionString");
                if (string.IsNullOrEmpty(conn))
                {
                    result.Errors.Add("ไม่พบ ConnectionString ชื่อ MuangThaiDemoConnectionString ใน appsettings/user-secrets");
                    return result;
                }
                connectionString = conn;
            }
            catch (Exception ex)
            {
                log.Error("Migration: read connection string failed.", ex);
                result.Errors.Add("อ่าน ConnectionString ไม่ได้: " + ex.Message);
                return result;
            }

            string migrationsPath = null;
            try
            {
                migrationsPath = AppHttp.MapContentPath("Scripts/Migrations");
                if (!Directory.Exists(migrationsPath))
                {
                    result.Errors.Add("ไม่พบโฟลเดอร์ Scripts/Migrations");
                    return result;
                }
            }
            catch (Exception ex)
            {
                log.Error("Migration: resolve Migrations path failed.", ex);
                result.Errors.Add("หาโฟลเดอร์ Migrations ไม่ได้: " + ex.Message);
                return result;
            }

            var files = Directory.GetFiles(migrationsPath, "*.sql")
                .Select(Path.GetFileName)
                .Where(f => f != null)
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (files.Count == 0)
            {
                result.Success = true;
                return result;
            }

            HashSet<string> appliedSet;
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                EnsureMigrationHistoryTable(conn);
                appliedSet = GetAppliedScriptNames(conn);
            }

            foreach (var fileName in files)
            {
                if (appliedSet.Contains(fileName, StringComparer.OrdinalIgnoreCase))
                    continue;

                string fullPath = Path.Combine(migrationsPath, fileName);
                string content;
                try
                {
                    content = System.IO.File.ReadAllText(fullPath, Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    log.Error("Migration: read file failed: " + fileName, ex);
                    result.Errors.Add(fileName + ": อ่านไฟล์ไม่ได้ - " + ex.Message);
                    result.LastError = result.Errors[result.Errors.Count - 1];
                    return result;
                }

                var batches = SplitSqlBatches(content);
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (var batch in batches)
                            {
                                if (string.IsNullOrWhiteSpace(batch))
                                    continue;
                                using (var cmd = new SqlCommand(batch, conn, tran))
                                {
                                    cmd.CommandTimeout = 120;
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            using (var cmd = new SqlCommand(
                                "INSERT INTO dbo.__DbMigrationHistory (ScriptName, AppliedOn) VALUES (@name, SYSUTCDATETIME())", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@name", fileName);
                                cmd.ExecuteNonQuery();
                            }
                            tran.Commit();
                            result.Applied.Add(fileName);
                            log.Info("Migration applied: " + fileName);
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            log.Error("Migration failed: " + fileName, ex);
                            result.Errors.Add(fileName + ": " + ex.Message);
                            result.LastError = result.Errors[result.Errors.Count - 1];
                            return result;
                        }
                    }
                }
            }

            result.Success = true;
            return result;
        }

        private void EnsureMigrationHistoryTable(SqlConnection conn)
        {
            const string checkSql = "SELECT 1 FROM sys.tables WHERE name = '__DbMigrationHistory' AND schema_id = SCHEMA_ID('dbo')";
            using (var cmd = new SqlCommand(checkSql, conn))
            {
                var exists = cmd.ExecuteScalar();
                if (exists != null && exists != DBNull.Value)
                    return;
            }

            var createSql = @"IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = '__DbMigrationHistory' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.__DbMigrationHistory (
        Id INT IDENTITY(1,1) NOT NULL,
        ScriptName NVARCHAR(255) NOT NULL,
        AppliedOn DATETIME2(7) NOT NULL CONSTRAINT DF___DbMigrationHistory_AppliedOn DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK___DbMigrationHistory PRIMARY KEY (Id)
    );
    CREATE UNIQUE INDEX IX___DbMigrationHistory_ScriptName ON dbo.__DbMigrationHistory (ScriptName);
END";
            using (var cmd = new SqlCommand(createSql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private HashSet<string> GetAppliedScriptNames(SqlConnection conn)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = new SqlCommand("SELECT ScriptName FROM dbo.__DbMigrationHistory", conn))
            using (var rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    var name = rdr.GetString(0);
                    if (!string.IsNullOrEmpty(name))
                        set.Add(name);
                }
            }
            return set;
        }

        /// <summary>
        /// แยกข้อความ SQL เป็น batch ตาม GO (บรรทัดเดียวว่า GO)
        /// </summary>
        private static List<string> SplitSqlBatches(string sql)
        {
            var batches = new List<string>();
            var current = new StringBuilder();
            using (var reader = new StringReader(sql))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
                    {
                        if (current.Length > 0)
                        {
                            batches.Add(current.ToString());
                            current.Clear();
                        }
                    }
                    else
                    {
                        if (current.Length > 0)
                            current.AppendLine();
                        current.Append(line);
                    }
                }
            }
            if (current.Length > 0)
                batches.Add(current.ToString());
            return batches;
        }

        private bool IsAuthorized()
        {
            return Session[MigrationSessionKey] != null && Session[MigrationSessionKey] is bool && (bool)Session[MigrationSessionKey];
        }
    }

    internal class MigrationRunResult
    {
        public bool Success { get; set; }
        public List<string> Applied { get; set; } = new List<string>();
        public List<string> Errors { get; set; } = new List<string>();
        public string LastError { get; set; }
    }
}

