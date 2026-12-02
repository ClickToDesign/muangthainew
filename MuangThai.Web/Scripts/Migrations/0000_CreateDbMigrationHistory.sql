-- ตารางเก็บประวัติการรัน migration (ใช้โดย Migration Runner)
-- รันสคริปต์นี้ครั้งเดียวบนแต่ละ DB (หรือให้ Runner สร้างอัตโนมัติถ้ายังไม่มีตาราง)

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = '__DbMigrationHistory' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.__DbMigrationHistory (
        Id          INT IDENTITY(1,1) NOT NULL,
        ScriptName  NVARCHAR(255) NOT NULL,
        AppliedOn   DATETIME2(7) NOT NULL CONSTRAINT DF___DbMigrationHistory_AppliedOn DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK___DbMigrationHistory PRIMARY KEY (Id)
    );
    CREATE UNIQUE INDEX IX___DbMigrationHistory_ScriptName ON dbo.__DbMigrationHistory (ScriptName);
END
GO
