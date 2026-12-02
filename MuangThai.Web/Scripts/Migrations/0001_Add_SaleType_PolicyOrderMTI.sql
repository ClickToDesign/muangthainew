-- เพิ่มคอลัมน์ SaleType ในตาราง PolicyOrderMTI สำหรับเก็บวิธีการนำเสนอขาย (1=สาขาธนาคาร, 2=นอกสถานที่ของธนาคาร)
-- รันสคริปต์นี้ก่อน จากนั้นใน Visual Studio ให้ Right-click ไฟล์ LinqDataClasses.dbml -> Run Custom Tool เพื่อ regenerate designer

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.PolicyOrderMTI') AND name = 'SaleType'
)
BEGIN
    ALTER TABLE dbo.PolicyOrderMTI
    ADD SaleType VARCHAR(5) NULL;
END
GO
