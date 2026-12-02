-- เพิ่มคอลัมน์ช่วงเวลาคุ้มครอง พ.ร.บ. ในตาราง PolOrderMotorMTI
-- รันสคริปต์นี้ก่อน จากนั้นใน Visual Studio ให้ Right-click ไฟล์ LinqDataClasses.dbml -> Run Custom Tool เพื่อ regenerate designer

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'CPEffectiveDt'
)
BEGIN
    ALTER TABLE dbo.PolOrderMotorMTI
    ADD CPEffectiveDt DATE NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'CPExpirationDt'
)
BEGIN
    ALTER TABLE dbo.PolOrderMotorMTI
    ADD CPExpirationDt DATE NULL;
END
GO
