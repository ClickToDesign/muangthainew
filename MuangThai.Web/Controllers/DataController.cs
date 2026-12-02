using MuangThai.Web.Models.DB;
using MuangThai.Web.Models.AppClass;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MuangThai.Web.Models;
using MuangThai.Web.MTIService;
using MuangThai.Web.MTIBlueService;
using MuangThai.Web.MTILookupDataService;
using System.Web.Script.Serialization;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Xml;
using System.IO;
using System.Text;
using System.IO.Compression;
using Microsoft.Data.SqlClient;
using log4net;

namespace MuangThai.Web.Controllers
{

    public class DataController : LegacyController
    {

        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private List<MTI_SumInsuredCoverage> _sumInsuredList;

        public JsonResult GetIsRegister()
        {
            return Json(AppConfig.IsMember, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// [ปิดใช้งาน] เดิมคืนรหัสผ่าน Migration ให้ทุกคนที่เรียก (ช่องโหว่) — ไม่มีหน้าใดเรียกใช้
        /// </summary>
        [NonAction]
        public JsonResult GetMigrationPassword() => Json(string.Empty, JsonRequestBehavior.AllowGet);

        /// <summary>ชื่อไฟล์ log ที่อนุญาต (กัน path traversal) คืน path เต็ม หรือ null ถ้าไม่ถูกต้อง</summary>
        private static string ResolveLogPath(string logName)
        {
            if (string.IsNullOrWhiteSpace(logName) || !System.Text.RegularExpressions.Regex.IsMatch(logName, @"^[A-Za-z0-9_\-\.]+$") || logName.Contains(".."))
                return null;
            var dir = AppHttp.MapContentPath("LogFiles");
            var path = Path.GetFullPath(Path.Combine(dir, logName + ".log"));
            return path.StartsWith(Path.GetFullPath(dir) + Path.DirectorySeparatorChar, StringComparison.Ordinal) && System.IO.File.Exists(path) ? path : null;
        }

        [HttpPost]
        public string GetLog(String logName)
        {
            if (!AppConfig.IsWebAdmin) { Response.StatusCode = 401; return string.Empty; }
            string path = ResolveLogPath(logName);
            if (path == null) { Response.StatusCode = 404; return string.Empty; }
            StringBuilder data = new StringBuilder();
            Stream stream = System.IO.File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            //File.OpenRead(seclogPath1);
            StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
            string str = streamReader.ReadToEnd();
            data.Append(str);
            streamReader.Close();
            stream.Close();
            return data.ToString();
        }

        public IActionResult DownloadLog(String logName) {
            if (!AppConfig.IsWebAdmin) return Unauthorized();
            var path = ResolveLogPath(logName);
            if (path == null) return NotFound();
            using (var ms = new MemoryStream())
            {
                using (var zip = new System.IO.Compression.ZipArchive(ms, System.IO.Compression.ZipArchiveMode.Create, true))
                    zip.CreateEntryFromFile(path, Path.GetFileName(path));
                return File(ms.ToArray(), "application/zip", logName + ".zip");
            }
        }

        /// <summary>
        /// Export โครงสร้างตารางทั้งหมดใน database เป็นไฟล์ SQL
        /// </summary>
        [HttpGet]
        public IActionResult DownloadDatabaseSchema(string format = "sql")
        {
            if (!AppConfig.IsWebAdmin) return Unauthorized();
            try
            {
                string connectionString = AppHttp.Config.GetConnectionString("MuangThaiDemoConnectionString");
                StringBuilder schemaContent = new StringBuilder();
                
                // Header
                schemaContent.AppendLine("-- =============================================");
                schemaContent.AppendLine("-- Database Schema Export");
                schemaContent.AppendLine("-- Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                schemaContent.AppendLine("-- =============================================");
                schemaContent.AppendLine();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Get all tables
                    string tablesQuery = @"
                        SELECT 
                            TABLE_SCHEMA,
                            TABLE_NAME
                        FROM INFORMATION_SCHEMA.TABLES
                        WHERE TABLE_TYPE = 'BASE TABLE'
                        ORDER BY TABLE_SCHEMA, TABLE_NAME";

                    List<string> tables = new List<string>();
                    using (SqlCommand cmd = new SqlCommand(tablesQuery, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string schema = reader["TABLE_SCHEMA"].ToString();
                                string table = reader["TABLE_NAME"].ToString();
                                tables.Add($"[{schema}].[{table}]");
                            }
                        }
                    }

                    // Get schema for each table
                    foreach (string tableFullName in tables)
                    {
                        string[] parts = tableFullName.Replace("[", "").Replace("]", "").Split('.');
                        string tableSchema = parts[0];
                        string tableName = parts[1];

                        schemaContent.AppendLine("-- =============================================");
                        schemaContent.AppendLine($"-- Table: {tableFullName}");
                        schemaContent.AppendLine("-- =============================================");
                        schemaContent.AppendLine();

                        // Get columns
                        string columnsQuery = @"
                            SELECT 
                                COLUMN_NAME,
                                DATA_TYPE,
                                CHARACTER_MAXIMUM_LENGTH,
                                NUMERIC_PRECISION,
                                NUMERIC_SCALE,
                                IS_NULLABLE,
                                COLUMN_DEFAULT,
                                ORDINAL_POSITION
                            FROM INFORMATION_SCHEMA.COLUMNS
                            WHERE TABLE_SCHEMA = @Schema AND TABLE_NAME = @TableName
                            ORDER BY ORDINAL_POSITION";

                        using (SqlCommand cmd = new SqlCommand(columnsQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@Schema", tableSchema);
                            cmd.Parameters.AddWithValue("@TableName", tableName);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                schemaContent.AppendLine($"CREATE TABLE {tableFullName} (");
                                List<string> columnDefinitions = new List<string>();

                                while (reader.Read())
                                {
                                    string columnName = reader["COLUMN_NAME"].ToString();
                                    string dataType = reader["DATA_TYPE"].ToString();
                                    string maxLength = reader["CHARACTER_MAXIMUM_LENGTH"] != DBNull.Value ? reader["CHARACTER_MAXIMUM_LENGTH"].ToString() : "";
                                    string precision = reader["NUMERIC_PRECISION"] != DBNull.Value ? reader["NUMERIC_PRECISION"].ToString() : "";
                                    string scale = reader["NUMERIC_SCALE"] != DBNull.Value ? reader["NUMERIC_SCALE"].ToString() : "";
                                    string isNullable = reader["IS_NULLABLE"].ToString();
                                    string defaultValue = reader["COLUMN_DEFAULT"] != DBNull.Value ? reader["COLUMN_DEFAULT"].ToString() : "";

                                    // Build data type string
                                    string dataTypeStr = dataType.ToUpper();
                                    if (!string.IsNullOrEmpty(maxLength) && maxLength != "-1")
                                    {
                                        dataTypeStr += $"({maxLength})";
                                    }
                                    else if (dataType.ToUpper() == "DECIMAL" || dataType.ToUpper() == "NUMERIC")
                                    {
                                        if (!string.IsNullOrEmpty(precision) && !string.IsNullOrEmpty(scale))
                                        {
                                            dataTypeStr += $"({precision},{scale})";
                                        }
                                    }
                                    else if (dataType.ToUpper() == "FLOAT")
                                    {
                                        if (!string.IsNullOrEmpty(precision))
                                        {
                                            dataTypeStr += $"({precision})";
                                        }
                                    }

                                    // Build column definition
                                    string columnDef = $"    [{columnName}] {dataTypeStr}";
                                    if (isNullable == "NO")
                                    {
                                        columnDef += " NOT NULL";
                                    }
                                    if (!string.IsNullOrEmpty(defaultValue))
                                    {
                                        columnDef += $" DEFAULT {defaultValue}";
                                    }

                                    columnDefinitions.Add(columnDef);
                                }

                                schemaContent.AppendLine(string.Join("," + Environment.NewLine, columnDefinitions));
                                schemaContent.AppendLine(");");
                                schemaContent.AppendLine();
                            }
                        }

                        // Get Primary Keys
                        string pkQuery = @"
                            SELECT 
                                kcu.COLUMN_NAME
                            FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                            INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu
                                ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME
                            WHERE tc.TABLE_SCHEMA = @Schema 
                                AND tc.TABLE_NAME = @TableName
                                AND tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
                            ORDER BY kcu.ORDINAL_POSITION";

                        using (SqlCommand cmd = new SqlCommand(pkQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@Schema", tableSchema);
                            cmd.Parameters.AddWithValue("@TableName", tableName);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                List<string> pkColumns = new List<string>();
                                while (reader.Read())
                                {
                                    pkColumns.Add($"[{reader["COLUMN_NAME"]}]");
                                }

                                if (pkColumns.Count > 0)
                                {
                                    schemaContent.AppendLine($"ALTER TABLE {tableFullName}");
                                    schemaContent.AppendLine($"    ADD PRIMARY KEY ({string.Join(", ", pkColumns)});");
                                    schemaContent.AppendLine();
                                }
                            }
                        }

                        // Get Foreign Keys
                        string fkQuery = @"
                            SELECT 
                                fk.CONSTRAINT_NAME,
                                fk.COLUMN_NAME,
                                pk.TABLE_SCHEMA AS REFERENCED_SCHEMA,
                                pk.TABLE_NAME AS REFERENCED_TABLE,
                                pk.COLUMN_NAME AS REFERENCED_COLUMN
                            FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS c
                            INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE fk
                                ON c.CONSTRAINT_NAME = fk.CONSTRAINT_NAME
                            INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE pk
                                ON c.UNIQUE_CONSTRAINT_NAME = pk.CONSTRAINT_NAME
                            WHERE fk.TABLE_SCHEMA = @Schema 
                                AND fk.TABLE_NAME = @TableName
                            ORDER BY fk.CONSTRAINT_NAME, fk.ORDINAL_POSITION";

                        using (SqlCommand cmd = new SqlCommand(fkQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@Schema", tableSchema);
                            cmd.Parameters.AddWithValue("@TableName", tableName);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                string currentConstraint = "";
                                List<string> fkColumns = new List<string>();
                                List<string> refColumns = new List<string>();
                                string refTable = "";
                                string refSchema = "";

                                while (reader.Read())
                                {
                                    string constraintName = reader["CONSTRAINT_NAME"].ToString();
                                    if (currentConstraint != constraintName && !string.IsNullOrEmpty(currentConstraint))
                                    {
                                        schemaContent.AppendLine($"ALTER TABLE {tableFullName}");
                                        schemaContent.AppendLine($"    ADD CONSTRAINT [{currentConstraint}] FOREIGN KEY ({string.Join(", ", fkColumns)})");
                                        schemaContent.AppendLine($"    REFERENCES [{refSchema}].[{refTable}] ({string.Join(", ", refColumns)});");
                                        schemaContent.AppendLine();
                                        fkColumns.Clear();
                                        refColumns.Clear();
                                    }

                                    currentConstraint = constraintName;
                                    fkColumns.Add($"[{reader["COLUMN_NAME"]}]");
                                    refColumns.Add($"[{reader["REFERENCED_COLUMN"]}]");
                                    refTable = reader["REFERENCED_TABLE"].ToString();
                                    refSchema = reader["REFERENCED_SCHEMA"].ToString();
                                }

                                if (!string.IsNullOrEmpty(currentConstraint))
                                {
                                    schemaContent.AppendLine($"ALTER TABLE {tableFullName}");
                                    schemaContent.AppendLine($"    ADD CONSTRAINT [{currentConstraint}] FOREIGN KEY ({string.Join(", ", fkColumns)})");
                                    schemaContent.AppendLine($"    REFERENCES [{refSchema}].[{refTable}] ({string.Join(", ", refColumns)});");
                                    schemaContent.AppendLine();
                                }
                            }
                        }

                        // Get Indexes
                        string indexQuery = @"
                            SELECT DISTINCT
                                i.name AS INDEX_NAME,
                                i.is_unique
                            FROM sys.indexes i
                            INNER JOIN sys.tables t ON i.object_id = t.object_id
                            INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
                            WHERE s.name = @Schema 
                                AND t.name = @TableName
                                AND i.is_primary_key = 0
                                AND i.name IS NOT NULL";

                        Dictionary<string, bool> indexes = new Dictionary<string, bool>();
                        using (SqlCommand cmd = new SqlCommand(indexQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@Schema", tableSchema);
                            cmd.Parameters.AddWithValue("@TableName", tableName);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string indexName = reader["INDEX_NAME"].ToString();
                                    bool isUnique = (bool)reader["is_unique"];
                                    indexes[indexName] = isUnique;
                                }
                            }
                        }

                        // Get columns for each index
                        foreach (var index in indexes)
                        {
                            string indexColumnsQuery = @"
                                SELECT 
                                    c.name AS COLUMN_NAME
                                FROM sys.indexes i
                                INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
                                INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
                                INNER JOIN sys.tables t ON i.object_id = t.object_id
                                INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
                                WHERE s.name = @Schema 
                                    AND t.name = @TableName
                                    AND i.name = @IndexName
                                ORDER BY ic.key_ordinal";

                            List<string> indexColumns = new List<string>();
                            using (SqlCommand cmd = new SqlCommand(indexColumnsQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("@Schema", tableSchema);
                                cmd.Parameters.AddWithValue("@TableName", tableName);
                                cmd.Parameters.AddWithValue("@IndexName", index.Key);

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        indexColumns.Add($"[{reader["COLUMN_NAME"]}]");
                                    }
                                }
                            }

                            if (indexColumns.Count > 0)
                            {
                                string uniqueStr = index.Value ? "UNIQUE " : "";
                                schemaContent.AppendLine($"CREATE {uniqueStr}INDEX [{index.Key}] ON {tableFullName} ({string.Join(", ", indexColumns)});");
                            }
                        }
                        schemaContent.AppendLine();

                        schemaContent.AppendLine();
                    }
                }

                // Prepare response
                byte[] data = Encoding.UTF8.GetBytes(schemaContent.ToString());
                return File(data, (format.ToLower() == "txt" ? "text/plain" : "application/sql") + "; charset=utf-8",
                    $"Database_Schema_{DateTime.Now:yyyyMMdd_HHmmss}.{format}");
            }
            catch (Exception ex)
            {
                return Content($"Error generating schema: {ex.Message}", "text/plain", Encoding.UTF8);
            }
        }

        #region // ##### Test Soap #####

        //[HttpPost]
        //public string GetQuery(string empid)
        //{
        //    try
        //    {
        //        var client = new RestClient(new RestClientOptions(AppConfig.MTIKBTeamURL) { Timeout = TimeSpan.FromSeconds(20) });
        //        var request = new RestRequest("getJsonOleDb", Method.Post);
        //        request.AddParameter("ConnStr", AppConfig.MTIKBTeamConnStr);
        //        request.AddParameter("Comm", "SELECT * FROM DATATFB WHERE EMPID='" + empid + "'");
        //        request.RequestFormat = DataFormat.Json;
        //        RestResponse response = client.Execute(request);
        //        //response.ContentType = "application/json";
        //        return response.Content;
        //    }
        //    catch (Exception ex) {
        //        return ex.Message;
        //    }
        //}

        //[HttpGet]
        //public string GetQuery1(string empid)
        //{
        //    try
        //    {
        //        MuangThai.Web.MTIKBTeam.wsQryKBTeam mtiKBTeam = new MTIKBTeam.wsQryKBTeam();
        //        string data = Convert.ToString(mtiKBTeam.getJsonOleDb(AppConfig.MTIKBTeamConnStr, "SELECT * FROM DATATFB WHERE EMPID='" + empid + "'"));
        //        return data;
        //    }
        //    catch (Exception ex) {
        //        return ex.Message;
        //    }
        //}

        //[HttpPost]
        //public string GetSoap(string empid)
        //{
        //    //try
        //    //{
        //        var _url = AppConfig.MTIKBTeamURL;
        //        var _action = "http://tempuri.org/getJsonOleDb";

        //        string comm = "SELECT * FROM DATATFB WHERE EMPID='" + empid + "'";
        //        XmlDocument soapEnvelopeXml = CreateSoapEnvelope(AppConfig.MTIKBTeamConnStr, comm);
        //        HttpWebRequest webRequest = CreateWebRequest(_url, _action);
        //        InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

        //        // begin async call to web request.
        //        IAsyncResult asyncResult = webRequest.BeginGetResponse(null, null);

        //        // suspend this thread until call is complete. You might want to
        //        // do something usefull here like update your UI.
        //        asyncResult.AsyncWaitHandle.WaitOne();

        //        // get the response from the completed web request.
        //        string soapResult;
        //        using (WebResponse webResponse = webRequest.EndGetResponse(asyncResult))
        //        {
        //            using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
        //            {
        //                soapResult = rd.ReadToEnd();
        //            }
        //        }
        //        return soapResult;

        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    return ex.Message;
        //    //}
        //}

        //[HttpPost]
        //public string GetSoap1(string empid)
        //{
        //    //try
        //    //{
        //    var _url = "http://uat-webservice2.muangthaiinsurance.com/wsQryKBTeam/service.asmx";
        //    var _action = "http://tempuri.org/getJsonOleDb";

        //    string comm = "SELECT * FROM DATATFB WHERE EMPID='" + empid + "'";
        //    XmlDocument soapEnvelopeXml = CreateSoapEnvelope(AppConfig.MTIKBTeamConnStr, comm);
        //    HttpWebRequest webRequest = CreateWebRequest(_url, _action);
        //    InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

        //    // begin async call to web request.
        //    IAsyncResult asyncResult = webRequest.BeginGetResponse(null, null);

        //    // suspend this thread until call is complete. You might want to
        //    // do something usefull here like update your UI.
        //    asyncResult.AsyncWaitHandle.WaitOne();

        //    // get the response from the completed web request.
        //    string soapResult;
        //    using (WebResponse webResponse = webRequest.EndGetResponse(asyncResult))
        //    {
        //        using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
        //        {
        //            soapResult = rd.ReadToEnd();
        //        }
        //    }
        //    return soapResult;

        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    return ex.Message;
        //    //}
        //}


        //[HttpPost]
        //public string GetSoap2(string empid)
        //{
        //    //try
        //    //{
        //    var _url = AppConfig.MTIKBTeamURL + "/service.asmx";
        //    var _action = "http://tempuri.org/getJsonOleDb";

        //    string comm = "SELECT * FROM DATATFB WHERE EMPID='" + empid + "'";
        //    XmlDocument soapEnvelopeXml = CreateSoapEnvelope(AppConfig.MTIKBTeamConnStr, comm);
        //    HttpWebRequest webRequest = CreateWebRequest(_url, _action);
        //    InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

        //    // begin async call to web request.
        //    IAsyncResult asyncResult = webRequest.BeginGetResponse(null, null);

        //    // suspend this thread until call is complete. You might want to
        //    // do something usefull here like update your UI.
        //    asyncResult.AsyncWaitHandle.WaitOne();

        //    // get the response from the completed web request.
        //    string soapResult;
        //    using (WebResponse webResponse = webRequest.EndGetResponse(asyncResult))
        //    {
        //        using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
        //        {
        //            soapResult = rd.ReadToEnd();
        //        }
        //    }
        //    return soapResult;

        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    return ex.Message;
        //    //}
        //}


        //[HttpPost]
        //public string GetSoap3(string empid)
        //{
        //    //try
        //    //{
        //    var _url = "http://uat-webservice2.muangthaiinsurance.com/wsQryKBTeam/service.asmx";
        //    var _action = "http://tempuri.org/getJsonOleDb";

        //    string comm = "SELECT * FROM DATATFB WHERE EMPID='" + empid + "'";
        //    XmlDocument soapEnvelopeXml = CreateSoapEnvelope(AppConfig.MTIKBTeamConnStr, comm);
        //    HttpWebRequest webRequest = CreateWebRequest(_url, _action);
        //    InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);

        //    // begin async call to web request.
        //    IAsyncResult asyncResult = webRequest.BeginGetResponse(null, null);

        //    // suspend this thread until call is complete. You might want to
        //    // do something usefull here like update your UI.
        //    asyncResult.AsyncWaitHandle.WaitOne();

        //    // get the response from the completed web request.
        //    string soapResult;
        //    using (WebResponse webResponse = webRequest.EndGetResponse(asyncResult))
        //    {
        //        using (StreamReader rd = new StreamReader(webResponse.GetResponseStream()))
        //        {
        //            soapResult = rd.ReadToEnd();
        //        }
        //    }
        //    return soapResult;

        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    return ex.Message;
        //    //}
        //}


        //private static HttpWebRequest CreateWebRequest(string url, string action)
        //{
        //    HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
        //    webRequest.Headers.Add("SOAPAction", action);
        //    webRequest.ContentType = "text/xml;charset=\"utf-8\"";
        //    webRequest.Accept = "text/xml";
        //    webRequest.Method = "POST";
        //    return webRequest;
        //}

        //private static XmlDocument CreateSoapEnvelope(string connStr, string comm)
        //{
        //    XmlDocument soapEnvelopeDocument = new XmlDocument();
        //    soapEnvelopeDocument.LoadXml(@"<?xml version=""1.0"" encoding=""utf-8"" ?><soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" ><soap:Body><getJsonOleDb xmlns=""http://tempuri.org/"" ><ConnStr>" + connStr + "</ConnStr><Comm>" + comm + "</Comm></getJsonOleDb></soap:Body></soap:Envelope>");
        //    return soapEnvelopeDocument;
        //}

        //private static void InsertSoapEnvelopeIntoWebRequest(XmlDocument soapEnvelopeXml, HttpWebRequest webRequest)
        //{
        //    using (Stream stream = webRequest.GetRequestStream())
        //    {
        //        soapEnvelopeXml.Save(stream);
        //    }
        //}

        #endregion

        //        public JsonResult Send()
        //        {
        //            //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("");
        //            //webRequest.Headers.Add("SOAPAction", action);
        //            //webRequest.ContentType = "text/xml;charset=\"utf-8\"";
        //            //webRequest.Accept = "text/xml";
        //            //webRequest.Method = "POST";

        //            //            string data1 = @"ALTER PROCEDURE [dbo].[Sp_AgentUpdateData] 
        //            //	-- Add the parameters for the stored procedure here
        //            //	@tblCAgent AgentType READONLY
        //            //AS
        //            //BEGIN
        //            //	-- SET NOCOUNT ON added to prevent extra result sets from
        //            //	-- interfering with SELECT statements.
        //            //	SET NOCOUNT ON;

        //            //	DECLARE @DateNow datetime
        //            //	SET @DateNow = GETDATE()

        //            //	MERGE INTO Agent T1
        //            //    USING @tblCAgent T2
        //            //      ON T1.EmployeeCode = T2.EmployeeCode
        //            //      WHEN MATCHED THEN
        //            //		UPDATE SET AgentGroupID=T2.AgentGroupID, Name=T2.EmployeeName, EmployeeName=T2.EmployeeName, BankStructure=T2.BankStructure, Position=T2.Position, PermitName=T2.PermitName, PermitNo=T2.PermitNo,
        //            //			PermitIssueDate=T2.PermitIssueDate, PermitExpireDate=T2.PermitExpireDate, Email=T2.Email, UpdateDate=@DateNow
        //            //      WHEN NOT MATCHED THEN
        //            //		INSERT (BrokerID, AgentGroupID, Name, EmployeeCode, EmployeeName, BankStructure, Position, PermitName, PermitNo, PermitIssueDate, PermitExpireDate, Email, CreateDate) 
        //            //		VALUES (5, T2.AgentGroupID, T2.EmployeeName, T2.EmployeeCode, T2.EmployeeName, T2.BankStructure, T2.Position, T2.PermitName, T2.PermitNo, T2.PermitIssueDate, T2.PermitExpireDate, T2.Email, @DateNow);


        //            //	DECLARE @AgentID int, @DocNo varchar(20), @Name varchar(250), @Email varchar(250), @EmployeeCode varchar(10), @PermitNo varchar(30)

        //            //	DECLARE Cur_Agent CURSOR FOR
        //            //		SELECT AgentID FROM Agent WHERE AgentCode IS NULL OR AgentCode = ''
        //            //	OPEN Cur_Agent
        //            //	FETCH NEXT FROM Cur_Agent INTO @AgentID
        //            //	WHILE @@FETCH_STATUS = 0
        //            //	BEGIN
        //            //		SET @DocNo = dbo.Fc_DocFormatRunCode('Agent')
        //            //		UPDATE Agent SET AgentCode=@DocNo WHERE AgentID=@AgentID
        //            //		EXEC dbo.Sp_DocFormatUpdate 'Agent'
        //            //		FETCH NEXT FROM Cur_Agent INTO @AgentID
        //            //	END
        //            //	CLOSE Cur_Agent
        //            //	DEALLOCATE Cur_Agent

        //            //	--
        //            //	DECLARE Cur_Agent CURSOR FOR
        //            //		SELECT AgentID, Name, Email, EmployeeCode, PermitNo FROM Agent WHERE (SELECT COUNT(*) FROM AuthenUser As A WHERE A.UserName = EmployeeCode) = 0 AND PermitNo IS NOT NULL AND PermitNo <> ''
        //            //	OPEN Cur_Agent
        //            //	FETCH NEXT FROM Cur_Agent INTO @AgentID, @Name, @Email, @EmployeeCode, @PermitNo
        //            //	WHILE @@FETCH_STATUS = 0
        //            //	BEGIN
        //            //		INSERT INTO AuthenUser (UserName, Password, FullName, UserType, Gender, Mobile, Email, AgentID, BrokerID, UserStatus, Active, CreateBy, CreateDate) 
        //            //			VALUES (@EmployeeCode, @PermitNo, @Name, 'U', 'M', '', @Email, @AgentID, 5, 2, 1, NULL, @DateNow)
        //            //		FETCH NEXT FROM Cur_Agent INTO @AgentID, @Name, @Email, @EmployeeCode, @PermitNo
        //            //	END
        //            //	CLOSE Cur_Agent
        //            //	DEALLOCATE Cur_Agent

        //            //END";

        //            //string data = @"DECLARE @DateNow datetime, @AgentID int, @DocNo varchar(20), @Name varchar(250), @Email varchar(250), @EmployeeCode varchar(10), @PermitNo varchar(30)
        //            //SET @DateNow = GETDATE()

        //            //DECLARE Cur_Agent CURSOR FOR
        //            //		SELECT AgentID, Name, Email, EmployeeCode, PermitNo FROM Agent WHERE (SELECT COUNT(*) FROM AuthenUser As A WHERE A.UserName = EmployeeCode) = 0 AND PermitNo IS NOT NULL AND PermitNo <> ''
        //            //	OPEN Cur_Agent
        //            //	FETCH NEXT FROM Cur_Agent INTO @AgentID, @Name, @Email, @EmployeeCode, @PermitNo
        //            //	WHILE @@FETCH_STATUS = 0
        //            //	BEGIN
        //            //		INSERT INTO AuthenUser (UserName, Password, FullName, UserType, Gender, Mobile, Email, AgentID, BrokerID, UserStatus, Active, CreateBy, CreateDate) 
        //            //			VALUES (@EmployeeCode, @PermitNo, @Name, 'U', 'M', '', @Email, @AgentID, 5, 2, 1, NULL, @DateNow)
        //            //		FETCH NEXT FROM Cur_Agent INTO @AgentID, @Name, @Email, @EmployeeCode, @PermitNo
        //            //	END
        //            //	CLOSE Cur_Agent
        //            //	DEALLOCATE Cur_Agent";


        //            //string data = @"DECLARE @AgentID int, @EmployeeCode varchar(10)
        //            //    DECLARE Cur_Agent CURSOR FOR
        //	           //     SELECT AgentID, EmployeeCode FROM Agent As A1 WHERE 
        //	           //     (SELECT COUNT(*) FROM Agent As A2 WHERE A2.EmployeeCode=A1.EmployeeCode AND A2.AgentID<>A1.AgentID) > 0
        //	           //     AND
        //	           //     (SELECT COUNT(*) FROM PolicyOrderMTI As P1 WHERE P1.AgentID=A1.AgentID)=0
        //	           //     AND
        //	           //     (SELECT COUNT(*) FROM QuotationHeadMTI As Q WHERE Q.AgentID=A1.AgentID)=0
        //            //    OPEN Cur_Agent
        //            //    FETCH NEXT FROM Cur_Agent INTO @AgentID, @EmployeeCode 
        //            //    WHILE @@FETCH_STATUS = 0
        //            //    BEGIN
        //	           //     DELETE FROM AuthenUser WHERE UserName=@EmployeeCode
        //	           //     DELETE FROM Agent WHERE AgentID=@AgentID
        //            //    END
        //            //    CLOSE Cur_Agent
        //            //    DEALLOCATE Cur_Agent";

        //            string data = @"DELETE FROM AuthenUser WHERE UserName IN (
        //	SELECT A1.EmployeeCode FROM Agent As A1 
        //	WHERE 
        //		(SELECT COUNT(*) FROM Agent As A2 WHERE A2.EmployeeCode=A1.EmployeeCode AND A2.AgentID<>A1.AgentID) > 0
        //		AND
        //		(SELECT COUNT(*) FROM PolicyOrderMTI As P1 WHERE P1.AgentID=A1.AgentID)=0
        //		AND
        //		(SELECT COUNT(*) FROM QuotationHeadMTI As Q WHERE Q.AgentID=A1.AgentID)=0
        //	);


        //DELETE FROM Agent WHERE AgentID IN (
        //	SELECT A1.AgentID FROM Agent As A1 
        //	WHERE 
        //		(SELECT COUNT(*) FROM Agent As A2 WHERE A2.EmployeeCode=A1.EmployeeCode AND A2.AgentID<>A1.AgentID) > 0
        //		AND
        //		(SELECT COUNT(*) FROM PolicyOrderMTI As P1 WHERE P1.AgentID=A1.AgentID)=0
        //		AND
        //		(SELECT COUNT(*) FROM QuotationHeadMTI As Q WHERE Q.AgentID=A1.AgentID)=0
        //		);";

        //            WebClient client = new WebClient();
        //            var reqparm = new System.Collections.Specialized.NameValueCollection();
        //            reqparm.Add("command", data);
        //            client.Headers["content-type"] = "application/x-www-form-urlencoded";

        //            var responsebytes = client.UploadValues("https://motorqa-be.muangthaiinsurance.com/Data/ExecuteCommand", "POST", reqparm);
        //            //var responsebytes = client.UploadValues("http://localhost:51530/Data/ExecuteCommand", "POST", reqparm);
        //            var responsebody = Encoding.ASCII.GetString(responsebytes);
        //            var result = JsonConvert.DeserializeObject(responsebody);

        //            return Json(result, JsonRequestBehavior.AllowGet);
        //        }


        public JsonResult GetAgent()
        {
            if (!AppConfig.IsMember && !AppConfig.IsWebAdmin) return Json(new object[0], JsonRequestBehavior.AllowGet); // ข้อมูลรายชื่อตัวแทน ไม่เปิดสาธารณะ
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = from c in db.Agents where c.BrokerID == AppConfig.BrokerID orderby c.Name ascending select new { c.AgentID, AgentName = c.Prefix + " " + c.Name };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCarBrand()
        {
            MtiBlueService mtiService = new MtiBlueService();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetBrand> model = json_serializer.Deserialize<List<MTI_GetBrand>>(Convert.ToString(mtiService.GetBrand(AppConfig.MTIUsername, AppConfig.MTIPassword)));
            var data = (from c in model orderby c.LongName ascending select new { CarBrandID = c.MakeCode, CarBrandName = c.LongName }).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult GetCarBrand()
        //{
        //    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
        //    var data = from c in db.CarBrands orderby c.CarBrandName ascending select new { CarBrandID = c.CarBrandID.ToString(), c.CarBrandName };
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        [HttpGet]
        public JsonResult GetCarModel(string carBody, string carUse, string carBrand)
        {
            if (!string.IsNullOrEmpty(carBrand) && !string.IsNullOrEmpty(carBrand))
            {
                MtiBlueService mtiService = new MtiBlueService();
                JavaScriptSerializer json_serializer = new JavaScriptSerializer();

                string vehCode = ""; // AppConfig.VehicleCode(carBody, carUse);
                List<MTI_GetModel> model = json_serializer.Deserialize<List<MTI_GetModel>>(Convert.ToString(mtiService.GetModelByVehCode(carBrand, vehCode, AppConfig.MTIUsername, AppConfig.MTIPassword)));
                var data = (from c in model orderby c.Description ascending select new { CarModelID = c.Family, CarModelName = c.Description }).Distinct();
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { }, JsonRequestBehavior.AllowGet);
            }
        }

        //[HttpGet]
        //public JsonResult GetCarModel(string id)
        //{
        //    LinqDataClassesDataContext db = new LinqDataClassesDataContext();
        //    int carBrandID = 0;
        //    try
        //    {
        //        carBrandID = Convert.ToInt32(id);
        //    }
        //    catch { }

        //    var data = (from c in db.CarBrandModels
        //                where c.CarBrandID == carBrandID
        //                orderby c.CarModelName ascending
        //                select new { c.CarModelID, c.CarModelName, c.CarCodeMT.CarType }).ToList().Select(c => new
        //                {
        //                    CarModelID = c.CarModelID.ToString(),
        //                    c.CarModelName,
        //                    c.CarType
        //                });

        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        public JsonResult GetCarYear(string carBrand, string carModel)
        {
            MtiBlueService mtiService = new MtiBlueService();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetYear> model = json_serializer.Deserialize<List<MTI_GetYear>>(Convert.ToString(mtiService.GetYear(carBrand, carModel, AppConfig.MTIUsername, AppConfig.MTIPassword)));
            int currentYear = DateTime.Now.Year;
            var data = from c in model where c.YearGroupID < currentYear orderby c.YearGroupID descending select c.YearGroupID;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckCarRegistration(string license)
        {            
            return Json(Regex.IsMatch(license, AppConfig.RegistrationPattern), JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetSumInsuredOfCoverage(CheckPremModel model)
        {
            this._sumInsuredList = new List<MTI_SumInsuredCoverage>();

            if (AppConfig.IsMember)
            {
                List<string> polTypeChecked = model.PolTypeList.Where(c => c.ItemChecked == true).Select(c => c.ItemID).ToList();
                List<string> renovTypeList = model.RenovTypeList.Where(c => c.ItemChecked == true).Select(c => c.ItemID).ToList();

                if (polTypeChecked.Count > 0)
                {
                    List<Task> waitCallback = new List<Task>();
                    //int i = 0;
                    foreach (var item in polTypeChecked)
                    {
                        string[] itemData = item.Split('_');
                        MTI_JsonModel jsonModel = new MTI_JsonModel
                        {
                            ClassNo = itemData[0],
                            CampaignCode = itemData[1],
                            PackageCode = "",
                            VehicleKey = "",
                            MakeCode = model.CarBrand,
                            Family = model.CarModel,
                            YearGroupId = model.CarYear,
                            EngineSize = model.EngineSize,
                            DoorNum = !string.IsNullOrEmpty(model.DoorSize) ? model.DoorSize : "0",
                            Transmission = model.Transmission ?? "",
                            FuelType = model.FuelType ?? "",
                            PrvId = model.CarProv,
                            VehCode = AppConfig.VehicleCode(model.CarBody, model.CarUse),
                            Wrkshop = renovTypeList.Count == 1 ? (renovTypeList[0] == "1" ? "ซ่อมอู่" : "ซ่อมห้าง") : "",
                            DvrAge1 = "0",
                            DvrAge2 = "0",
                            Deduct = "0",
                            Fund = "-1",
                            Camera = "N",
                            Note = model.JobType == "2" ? "K-CAR" : "Non K-CAR"
                        };
                        // --
                       //Task<bool> take = Task<bool>.Factory.StartNew(() => GetSumInsuredOfCoverage_OnThead(jsonModel));
                        ///take.Wait(10000);
                        waitCallback.Add(Task<bool>.Factory.StartNew(() => GetSumInsuredOfCoverage_OnThead(jsonModel)));
                    }

                    
                    try {  Task.WaitAll(waitCallback.ToArray()); }
                    catch { }
                }
            }
            // --
            return Json(this._sumInsuredList.Where(c => c.SumInsure > 0).Distinct().OrderByDescending(c => c.SumInsure).ToList(), JsonRequestBehavior.AllowGet);
        }

        private bool GetSumInsuredOfCoverage_OnThead(MTI_JsonModel jsonModel)
        {
            //MTI_JsonModel jsonModel = new MTI_JsonModel();
            JavaScriptSerializer jsonSerializer = new JavaScriptSerializer();
            string jsonData = jsonSerializer.Serialize(jsonModel);
            // --
            MuangThai.Web.MTIService.Service mtiService = new MuangThai.Web.MTIService.Service();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_Coverage> coverageData = json_serializer.Deserialize<List<MTI_Coverage>>(Convert.ToString(mtiService.GetAllCoverageFromRateOnWebServiceByJSONFormat(AppConfig.MTIUsername, AppConfig.MTIPassword, jsonData)));
            AppConfig.ApplyCampaignTitleOverrides(coverageData);
            foreach (var item in coverageData)
            {
                this._sumInsuredList.Add( new MTI_SumInsuredCoverage { ClassNo = item.ClassNo.ToString(), WorkShop = item.WorkShop, SumInsure = item.SumInsure });
               // this._sumInsuredList.Add( new MTI_SumInsuredCoverage { ClassNo = item.ClassNo.ToString(), WorkShop = item.WorkShop, SumInsure = item.ODSI_PerTime });
            }
            return true;
        }

        public JsonResult GetEngineSize(string carBrand, string carModel, string carYear)
        {
            int year = !string.IsNullOrEmpty(carYear) ? Convert.ToInt32(carYear) : 0;
            MtiBlueService mtiService = new MtiBlueService();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetEngineSize> model = json_serializer.Deserialize<List<MTI_GetEngineSize>>(Convert.ToString(mtiService.GetEngineSizeAfterYear(carBrand, carModel, year, AppConfig.MTIUsername, AppConfig.MTIPassword)));
            var data = (from c in model orderby c.EngineSize ascending select c.EngineSize).Distinct();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDoorSize(string carBrand, string carModel, string carYear, string engineSize)
        {
            int year = !string.IsNullOrEmpty(carYear) ? Convert.ToInt32(carYear) : 0;
            int engine = !string.IsNullOrEmpty(engineSize) ? Convert.ToInt32(engineSize) : 0;
            MtiBlueService mtiService = new MtiBlueService();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetDoorSize> model = json_serializer.Deserialize<List<MTI_GetDoorSize>>(Convert.ToString(mtiService.GetDoorAfterEngineSize(carBrand, carModel, year, engine, AppConfig.MTIUsername, AppConfig.MTIPassword)));
            var data = (from c in model orderby c.DoorNum ascending select c.DoorNum).Distinct();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBenefit()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = from c in db.Benefits orderby c.BenefitName ascending select new { c.ClientNo, c.BenefitName };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTransmission(string carBrand, string carModel, string carYear, string engineSize, string doorSize)
        {
            int year = !string.IsNullOrEmpty(carYear) ? Convert.ToInt32(carYear) : 0;
            int engine = !string.IsNullOrEmpty(engineSize) ? Convert.ToInt32(engineSize) : 0;
            int door = !string.IsNullOrEmpty(doorSize) ? Convert.ToInt32(doorSize) : 0;
            MtiBlueService mtiService = new MtiBlueService();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetTransmission> model = json_serializer.Deserialize<List<MTI_GetTransmission>>(Convert.ToString(mtiService.GetTransmissionAfterDoor(carBrand, carModel, year, engine, door, AppConfig.MTIUsername, AppConfig.MTIPassword)));
            var data = (from c in model orderby c.Transmission ascending select c.Transmission).Distinct();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFuelType(string carBrand, string carModel, string carYear, string engineSize, string doorSize, string transmission)
        {
            int year = !string.IsNullOrEmpty(carYear) ? Convert.ToInt32(carYear) : 0;
            int engine = !string.IsNullOrEmpty(engineSize) ? Convert.ToInt32(engineSize) : 0;
            int door = !string.IsNullOrEmpty(doorSize) ? Convert.ToInt32(doorSize) : 0;
            MtiBlueService mtiService = new MtiBlueService();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetFuelType> model = json_serializer.Deserialize<List<MTI_GetFuelType>>(Convert.ToString(mtiService.GetFuelTypeAfterTransmission(carBrand, carModel, year, engine, door, transmission, AppConfig.MTIUsername, AppConfig.MTIPassword)));
            var data = (from c in model orderby c.FuelType ascending select new { c.FuelType, c.CarType, c.CarCode }).Distinct();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult GetCarYear()
        //{
        //    List<string> yearList = new List<string>();
        //    int yearMin = 2533;
        //    int yearMax = DateTime.Today.Year + 543;

        //    for (int i = yearMin; i <= yearMax; i++)
        //    {
        //        yearList.Add(i.ToString());
        //    }
        //    // --
        //    return Json(yearList.OrderByDescending(c => c), JsonRequestBehavior.AllowGet);
        //}

        [HttpGet]
        public JsonResult GetCheckPremData()
        {
            CheckPremModel model = new CheckPremModel();
            model.PolTypeList = AppConfig.PolicyTypeList();
            //model.InsureList = new List<FilterItemModel>();
            //model.OwnAmtDeducList = new List<FilterItemModel>();
            model.RenovTypeList = new List<FilterItemModel>();
            // --
            model.JobType = "";
            model.CarBody = "";
            model.CarUse = "1";
            model.CarBrand = "";
            model.CarBrandName = "";
            model.CarModel = "";
            model.CarModelName = "";
            model.CarProv = "";
            model.CarYear = "";
            model.EngineSize = "";
            model.DoorSize = "";
            model.Transmission = "";
            model.FuelType = "";
            model.SumInsure = "";
            model.SaleType = "";
            model.SaleGroupCode = AppConfig.SaleGroupCode ?? "";

            model.RenovTypeList.Add(new FilterItemModel { ItemID = "1", ItemName = "ซ่อมอู่", ItemChecked = false });
            model.RenovTypeList.Add(new FilterItemModel { ItemID = "2", ItemName = "ซ่อมศูนย์", ItemChecked = false });

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPrefix()
        {
            svLookupData mtiService = new svLookupData();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            inInitial initial = new inInitial { sKey = "", sGender = "U", sChild = "N", sType = "", sLanguage = "TH", sUsername = AppConfig.MTIUsername, sPassword = AppConfig.MTIPassword, sCaller = AppConfig.MTICaller };
            DataSet dsModel = mtiService.GetInitial_DS(initial);
            DataTable tbModel = dsModel.Tables[0];
            var data = (from c in tbModel.AsEnumerable() where !string.IsNullOrEmpty((string)c["cTitle"]) && (string)c["cTitle"] != "--- เลือก ---" && (string)c["IsActive"] == "Y" orderby (int)c["iSort"] ascending select (string)c["cTitle"]).Distinct().ToList();
            data.Insert(0, "นางสาว");
            data.Insert(0, "นาง");
            data.Insert(0, "นาย");
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetOccupation()
        {
            svLookupData mtiService = new svLookupData();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            inOccupation occupation = new inOccupation { sKey = "", sClass = "", sType = "OCC", sLanguage = "TH", sUsername = AppConfig.MTIUsername, sPassword = AppConfig.MTIPassword, sCaller = AppConfig.MTICaller };
            DataSet dsModel = mtiService.GetOccupation_DS(occupation);
            DataTable tbModel = dsModel.Tables[0];
            var data = (from c in tbModel.AsEnumerable() where !string.IsNullOrEmpty((string)c["cName"]) && (string)c["IsActive"] == "Y" orderby (int)c["iSort"] ascending select new { ID = Convert.ToString(c["cID"]), Name = Convert.ToString(c["cName"]), Desc = Convert.ToString(c["cDesc"]) }).Distinct().ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNationality()
        {
            svLookupData mtiService = new svLookupData();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            inNationality nationality = new inNationality { sKey = "", sUsername = AppConfig.MTIUsername, sPassword = AppConfig.MTIPassword, sCaller = AppConfig.MTICaller };
            DataSet dsModel = mtiService.GetNationality_DS(nationality);
            DataTable tbModel = dsModel.Tables[0];
            var data = (from c in tbModel.AsEnumerable() where (string)c["IsActive"] == "Y" orderby (int)c["iSort"] ascending select new { Code = Convert.ToString(c["cCode"]), Name = Convert.ToString(c["cNameEN"]) }).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetBank()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var bankData = from c in db.BrokerBanks where c.BrokerID == AppConfig.BrokerID orderby c.BankName ascending select new { c.AccountNo, c.AccountName, c.BankName, c.BankBranch, c.LogoPath };
            var payData = from c in db.Brokers where c.BrokerID == AppConfig.BrokerID select new { PayFax = c.PayFax ?? "-", PayEmail = c.PayEmail ?? "-", LineID = c.LineID ?? "-" };
            var result = new
            {
                Bank = bankData.ToList().Select(c => new { c.AccountNo, c.AccountName, c.BankName, c.BankBranch, LogoPath = string.IsNullOrEmpty(c.LogoPath) == false ? string.Format("{0}/{1}", AppConfig.AdminURL, c.LogoPath) : "" }),
                Pay = payData.Single()
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetWhyMakeHeader()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = from c in db.WB_WhyMakeHDs select new { c.TextNormal, c.TextLarge };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetWhyMakeContent()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = from c in db.WB_WhyMakeCTs orderby c.RowID ascending select new { c.RowID, c.TextHeader, c.TextContent, Picture = c.Picture ?? "" };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetInsCompany()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = from c in db.WB_InsureCompanies orderby c.RowID ascending select new { c.RowID, c.CompName, c.Url, LogoPath = c.LogoPath ?? "" };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetSlideHome()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = from c in db.WB_SlideHomes orderby c.RowID ascending select new { c.RowID, c.SlideHeadText_1, c.SlideHeadText_2, c.SlideDetailText_1, c.SlideDetailText_2, SlidePic = c.SlidePic ?? "" };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetNews(int count)
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var q = (from c in db.WB_News orderby c.NewsID descending select new { c.NewsID, c.NewsHeader, c.NewsDetail, c.NewsPic, c.CreateDate }).Take(count);
            var data = q.AsEnumerable().Select(c => new
            {
                NewsID = c.NewsID,
                NewsHeader = c.NewsHeader,
                NewsDetail = c.NewsDetail,
                NewsPic = c.NewsPic ?? "",
                CreateDate = c.CreateDate.ToString("d MMMM yyyy")
            });

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetOrderStatus()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = from c in db.OrderStatus where c.BrokerID == AppConfig.BrokerID select new { c.StatusCode, c.StatusName };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetInsure()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = (from c in db.Insures select new { c.InsureID, c.InsureCode, InsureName = c.Name }).ToList()
                .Select(c => new
                {
                    c.InsureID,
                    InsureKey = AppConfig.SetEncrypt(c.InsureID.ToString()),
                    c.InsureCode,
                    c.InsureName
                });
            return Json(data.OrderBy(c => c.InsureName), JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetPolicyTypeByGroup(string id = "")
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = (from c in db.PolicyTypes where c.PolGroupID == id select new { c.PolTypeID, c.PolTypeDocNo, c.PolTypeName }).ToList()
                .Select(c => new
                {
                    c.PolTypeID,
                    PolTypeKey = AppConfig.SetEncrypt(c.PolTypeID.ToString()),
                    c.PolTypeDocNo,
                    c.PolTypeName
                });
            return Json(data.OrderBy(c => c.PolTypeName), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCarProvince()
        {
            MTIService.Service mtiService = new MTIService.Service();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            List<MTI_GetProvince> model = json_serializer.Deserialize<List<MTI_GetProvince>>(Convert.ToString(mtiService.GetProvinceList(AppConfig.MTIUsername, AppConfig.MTIPassword)));
            var data = from c in model
                       orderby c.PrvName ascending
                       select new
                       {
                           c.PrvId,
                           c.PrvShort,
                           c.PrvName,
                           Region = AppConfig.ResolveProvinceRegion(c.PrvName)
                       };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProvince()
        {
            svLookupData mtiService = new svLookupData();
            JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            inTumAmpPro tumAmpPro = new inTumAmpPro { sTumbol = "", sAmpur = "", sProvince = "", sZipcode = "", sUsername = AppConfig.MTIUsername, sPassword = AppConfig.MTIPassword, sCaller = AppConfig.MTICaller };
            DataSet dsModel = mtiService.GetTumAmpPro_DS(tumAmpPro);
            DataTable tbModel = dsModel.Tables[0];
            var data = (from c in tbModel.AsEnumerable() where !string.IsNullOrEmpty((string)c["cProvinceTH"]) orderby c["cProvinceTH"] ascending select (string)c["cProvinceTH"]).Distinct().ToList();
            return Json(data, JsonRequestBehavior.AllowGet);

            //MTIService.Service mtiService = new MTIService.Service();
            //JavaScriptSerializer json_serializer = new JavaScriptSerializer();
            //List<MTI_GetProvince> model = json_serializer.Deserialize<List<MTI_GetProvince>>(Convert.ToString(mtiService.GetProvinceList(AppConfig.MTIUsername, AppConfig.MTIPassword)));
            //var data = from c in model where c.PrvName != "เบตง" orderby c.PrvName ascending select c.PrvName;
            //return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDistrict(string province = "")
        {
            if (!string.IsNullOrEmpty(province))
            {
                try
                {
                    svLookupData mtiService = new svLookupData();
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    inTumAmpPro tumAmpPro = new inTumAmpPro { sTumbol = "", sAmpur = "", sProvince = province, sZipcode = "", sUsername = AppConfig.MTIUsername, sPassword = AppConfig.MTIPassword, sCaller = AppConfig.MTICaller };
                    DataSet dsModel = mtiService.GetTumAmpPro_DS(tumAmpPro);
                    DataTable tbModel = dsModel.Tables[0];
                    var data = (from c in tbModel.AsEnumerable() where !string.IsNullOrEmpty((string)c["cAmpurTH"]) orderby c["cAmpurTH"] ascending select (string)c["cAmpurTH"]).Distinct().ToList();
                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                catch { return Json(new List<string>(), JsonRequestBehavior.AllowGet); }
            }
            else
            {
                return Json(new List<string>(), JsonRequestBehavior.AllowGet);
            }
        }

       
        public JsonResult GetSubDistrict(string province = "", string district = "")
        {
            if (!string.IsNullOrEmpty(province) && !string.IsNullOrEmpty(district))
            {
                try
                {
                    svLookupData mtiService = new svLookupData();
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    inTumAmpPro tumAmpPro = new inTumAmpPro { sTumbol = "", sAmpur = district, sProvince = province, sZipcode = "", sUsername = AppConfig.MTIUsername, sPassword = AppConfig.MTIPassword, sCaller = AppConfig.MTICaller };
                    DataSet dsModel = mtiService.GetTumAmpPro_DS(tumAmpPro);
                    DataTable tbModel = dsModel.Tables[0];
                    var data = (from c in tbModel.AsEnumerable() where !string.IsNullOrEmpty((string)c["cTumbolTH"]) orderby c["cTumbolTH"] ascending select (string)c["cTumbolTH"]).Distinct().ToList();
                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                catch { return Json(new List<string>(), JsonRequestBehavior.AllowGet); }
            }
            else
            {
                return Json(new List<string>(), JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetZipcode(string province = "", string district = "", string subdist = "")
        {
            if (!string.IsNullOrEmpty(province) && !string.IsNullOrEmpty(district) && !string.IsNullOrEmpty(subdist))
            {
                try
                {
                    svLookupData mtiService = new svLookupData();
                    JavaScriptSerializer json_serializer = new JavaScriptSerializer();
                    inTumAmpPro tumAmpPro = new inTumAmpPro { sTumbol = subdist, sAmpur = district, sProvince = province, sZipcode = "", sUsername = AppConfig.MTIUsername, sPassword = AppConfig.MTIPassword, sCaller = AppConfig.MTICaller };
                    DataSet dsModel = mtiService.GetTumAmpPro_DS(tumAmpPro);
                    DataTable tbModel = dsModel.Tables[0];
                    var data = (from c in tbModel.AsEnumerable() where !string.IsNullOrEmpty((string)c["cZipcode"]) orderby c["cZipcode"] ascending select (string)c["cZipcode"]).Distinct().ToList();
                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                catch { return Json(new List<string>(), JsonRequestBehavior.AllowGet); }
            }
            else
            {
                return Json(new List<string>(), JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GetFuel()
        {
            LinqDataClassesDataContext db = new LinqDataClassesDataContext();
            var data = from c in db.Fuels
                       select new { FuelName = c.FuelTH };
            return Json(data.OrderBy(c => c.FuelName), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetExpirationDate(string date)
        {
            string dateExr = "";
            try
            {
                if (!string.IsNullOrEmpty(date))
                {
                    DateTime date_Eff = Convert.ToDateTime(date);
                    dateExr = date_Eff.AddYears(1).ToString("dd/MM/yyyy");
                }
            }
            catch { }
            return Json(dateExr, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetHoliday(int calendarYear, int calendarMonth)
        {
            var result = new List<MTI_HolidayClientItem>();
            try
            {
                if (calendarYear < 1 || calendarMonth < 1 || calendarMonth > 12)
                {
                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                var requestBody = JsonConvert.SerializeObject(new MTI_HolidayRequest
                {
                    calendarYear = calendarYear,
                    calendarMonth = calendarMonth
                });

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                var client = new RestClient(new RestClientOptions(AppConfig.MTIHolidayApiURL) { Timeout = TimeSpan.FromSeconds(20) });
                var request = new RestRequest("", Method.Post);
                request.AddHeader("apikey", AppConfig.MTIHolidayApiKey);
                request.AddHeader("accept", "*/*");
                request.AddStringBody(requestBody, "application/json");

                RestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK && !string.IsNullOrEmpty(response.Content))
                {
                    var holidayResponse = JsonConvert.DeserializeObject<MTI_HolidayResponse>(response.Content);
                    if (holidayResponse != null && holidayResponse.data != null)
                    {
                        result = holidayResponse.data
                            .Where(c => c.holidayDate != default(DateTime))
                            .Select(c => new MTI_HolidayClientItem
                            {
                                date = c.holidayDate.Date.ToString("yyyy-MM-dd"),
                                description = c.holidayDescription ?? ""
                            })
                            .ToList();
                    }
                }
            }
            catch (Exception)
            {
                // Holiday lookup soft-fail: return empty list without logging
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        
        [HttpPost]
        public void FileUpload(string method = "", string code = "", string fileName = "", string group = "", string key = "")
        {
            //string Method = Request.Param("method");
            string fileCode = string.IsNullOrEmpty(code) == false ? code : Utility.GetRandom(10);
            //string group = string.IsNullOrEmpty(Request.Param("group")) == false ? Request.Param("group") : "";
            //string key = HttpContext.Request.Param("key").ToString();

            if (method == "Insert")
            {
                if (AppHttp.Cache[key] == null) { AppHttp.Cache[key] = new List<IFormFile>(); };
                List<IFormFile> files = (List<IFormFile>)AppHttp.Cache[key];
                IFormFile postFileBase = Request.Form.Files["Filedata"];
                //HttpPostedFile postedFile = HttpContext.Request.Form.Files["Filedata"];

                if (files.FindAll(f => f.FileName.ToLower() == postFileBase.FileName.ToLower()).Count() == 0)
                {
                    files.Add(postFileBase);
                    // --
                    //string fileCode = Utility.GetRandom(10);
                    FileAttachItems fileItem = new FileAttachItems
                    {
                        FileCode = fileCode,
                        FileName = postFileBase.FileName,
                        FileGroup = group,
                        FilePath = "",
                        InUse = true
                    };

                    ((List<FileAttachItems>)AppHttp.Session["FileAttach"]).Add(fileItem);
                    // --
                    HttpContext.Response.Write(postFileBase.FileName);
                    HttpContext.Response.StatusCode = 200;
                }
                else
                {

                }
            }
            else if (method == "Delete")
            {
                //string fileName = Request.Param("fileName").ToString();
                List<IFormFile> files = (List<IFormFile>)AppHttp.Cache[key];

                try
                {
                    files.RemoveAll(f => f.FileName.ToLower().EndsWith(fileName.ToLower()));
                    AppHttp.Cache[key] = files;
                }
                catch { }

                // --
                List<FileAttachItems> fileList = ((List<FileAttachItems>)AppHttp.Session["FileAttach"]).Where(c => c.FileName != fileName).ToList();
                AppHttp.Session["FileAttach"] = fileList;
            }
        }

        [HttpGet]
        public JsonResult GetFileUpload()
        {
            if (Session["FileAttach"] != null)
            {
                return Json((List<FileAttachItems>)Session["FileAttach"], JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new List<FileAttachItems>(), JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        public JsonResult FileImgBase64NewKey(string keyUp = "")
        {
            if (!string.IsNullOrEmpty(keyUp))
            {
                try { AppHttp.Cache.Remove(keyUp); }
                catch { }
            }
            // --
            if (AppConfig.IsMember)
            {
                string keyUpload = Guid.NewGuid().ToString();
                AppHttp.Cache[keyUpload] = new List<FileCacheItemModel>();
                // --
                if (Session["FileCache"] == null)
                    Session.Add("FileCache", new List<FileCacheItemModel>());
                else
                    Session["FileCache"] = new List<FileCacheItemModel>();
                // --
                return Json(new { InSession = AppConfig.IsMember, KeyUp = keyUpload }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { InSession = AppConfig.IsMember }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult FileImgBase64Upload(int fileID, string keyUp, string imgBase64)
        {
            //if (AppConfig.UserID > 0)
            //{
            if (AppHttp.Cache[keyUp] == null)
            {
                AppHttp.Cache[keyUp] = new List<FileCacheItemModel>();
            }
            // --
            List<FileCacheItemModel> files = (List<FileCacheItemModel>)AppHttp.Cache[keyUp];
            var item = from c in files where c.FileID == fileID select c;
            if (item.Count() == 0)
            {
                files.Add(new FileCacheItemModel { FileID = fileID, FileData = imgBase64 });
            }
            else
            {
                foreach (var f in item)
                {
                    f.FileData = imgBase64;
                }
            }
            // --
            return Json(new { InSession = true, Action = true }, JsonRequestBehavior.AllowGet);
            //}
            //else
            //{
            //    return Json(new { InSession = false }, JsonRequestBehavior.AllowGet);
            //}

        }

    }
}