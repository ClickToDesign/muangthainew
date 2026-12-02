-- เพิ่มฟิลด์จาก QuotationDetailMTI ในตาราง PolOrderMotorMTI (ยกเว้น RowID, QuotID; VehicleKey, WorkShop, Deduct มีอยู่แล้ว)
-- รันสคริปต์นี้ก่อน จากนั้นใน Visual Studio ให้เปิด LinqDataClasses.dbml แล้วลากตาราง PolOrderMotorMTI ใหม่จาก Server Explorer หรือเพิ่ม Column ตามนี้ แล้ว Save (จะ regenerate .designer.cs)

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'ClassId')
    ALTER TABLE dbo.PolOrderMotorMTI ADD ClassId INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'ClassNo')
    ALTER TABLE dbo.PolOrderMotorMTI ADD ClassNo INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'ClassName')
    ALTER TABLE dbo.PolOrderMotorMTI ADD ClassName VARCHAR(250) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'CampaignCode')
    ALTER TABLE dbo.PolOrderMotorMTI ADD CampaignCode VARCHAR(20) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'CampaignTitle')
    ALTER TABLE dbo.PolOrderMotorMTI ADD CampaignTitle VARCHAR(250) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'CampaignDescription')
    ALTER TABLE dbo.PolOrderMotorMTI ADD CampaignDescription VARCHAR(250) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'PackageCode')
    ALTER TABLE dbo.PolOrderMotorMTI ADD PackageCode VARCHAR(20) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'VehicleCode')
    ALTER TABLE dbo.PolOrderMotorMTI ADD VehicleCode VARCHAR(20) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'PackageDescription')
    ALTER TABLE dbo.PolOrderMotorMTI ADD PackageDescription VARCHAR(250) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'CanAssignDriver')
    ALTER TABLE dbo.PolOrderMotorMTI ADD CanAssignDriver BIT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'TPBI_PerPerson')
    ALTER TABLE dbo.PolOrderMotorMTI ADD TPBI_PerPerson DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'TPBI_PerTime')
    ALTER TABLE dbo.PolOrderMotorMTI ADD TPBI_PerTime DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'TPPD')
    ALTER TABLE dbo.PolOrderMotorMTI ADD TPPD DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'Excess')
    ALTER TABLE dbo.PolOrderMotorMTI ADD Excess DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'FTSI')
    ALTER TABLE dbo.PolOrderMotorMTI ADD FTSI DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'ODSI_PerTime')
    ALTER TABLE dbo.PolOrderMotorMTI ADD ODSI_PerTime DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'Deduct_Schuldig')
    ALTER TABLE dbo.PolOrderMotorMTI ADD Deduct_Schuldig DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'Seat')
    ALTER TABLE dbo.PolOrderMotorMTI ADD Seat INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'DriverCount')
    ALTER TABLE dbo.PolOrderMotorMTI ADD DriverCount INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'RohYoh1')
    ALTER TABLE dbo.PolOrderMotorMTI ADD RohYoh1 DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'PassengerCount')
    ALTER TABLE dbo.PolOrderMotorMTI ADD PassengerCount INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'RohYoh1_PerPerson')
    ALTER TABLE dbo.PolOrderMotorMTI ADD RohYoh1_PerPerson DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'RohYoh2_PerPerson')
    ALTER TABLE dbo.PolOrderMotorMTI ADD RohYoh2_PerPerson DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'RohYoh3_PerTime')
    ALTER TABLE dbo.PolOrderMotorMTI ADD RohYoh3_PerTime DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'RohYoh1Premium')
    ALTER TABLE dbo.PolOrderMotorMTI ADD RohYoh1Premium DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'RohYoh2Premium')
    ALTER TABLE dbo.PolOrderMotorMTI ADD RohYoh2Premium DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'RohYoh3Premium')
    ALTER TABLE dbo.PolOrderMotorMTI ADD RohYoh3Premium DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'Burglary')
    ALTER TABLE dbo.PolOrderMotorMTI ADD Burglary DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'NameChangePremium')
    ALTER TABLE dbo.PolOrderMotorMTI ADD NameChangePremium DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'UnNameChangePremium')
    ALTER TABLE dbo.PolOrderMotorMTI ADD UnNameChangePremium DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'SumBasePremAndAllRohYoh')
    ALTER TABLE dbo.PolOrderMotorMTI ADD SumBasePremAndAllRohYoh DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'Fleet')
    ALTER TABLE dbo.PolOrderMotorMTI ADD Fleet DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'NCBType')
    ALTER TABLE dbo.PolOrderMotorMTI ADD NCBType VARCHAR(10) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'NCBLoad')
    ALTER TABLE dbo.PolOrderMotorMTI ADD NCBLoad DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'OtherDisc')
    ALTER TABLE dbo.PolOrderMotorMTI ADD OtherDisc DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'TotalLoadDisc')
    ALTER TABLE dbo.PolOrderMotorMTI ADD TotalLoadDisc DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'PrevRateCalc')
    ALTER TABLE dbo.PolOrderMotorMTI ADD PrevRateCalc VARCHAR(10) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'Gross')
    ALTER TABLE dbo.PolOrderMotorMTI ADD Gross DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'Stamp')
    ALTER TABLE dbo.PolOrderMotorMTI ADD Stamp DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'Vat')
    ALTER TABLE dbo.PolOrderMotorMTI ADD Vat DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'NetPremium')
    ALTER TABLE dbo.PolOrderMotorMTI ADD NetPremium DECIMAL(18,2) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.PolOrderMotorMTI') AND name = 'CoverageDetail')
    ALTER TABLE dbo.PolOrderMotorMTI ADD CoverageDetail VARCHAR(250) NULL;
GO
