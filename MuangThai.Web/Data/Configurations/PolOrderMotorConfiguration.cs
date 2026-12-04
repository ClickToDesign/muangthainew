using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolOrderMotorConfiguration : IEntityTypeConfiguration<PolOrderMotor>
{
    public void Configure(EntityTypeBuilder<PolOrderMotor> e)
    {
        e.ToTable("PolOrderMotor", "dbo");
        e.HasKey(x => x.PolOrderID);
        e.Property(x => x.PolOrderID).ValueGeneratedNever();
        e.Property(x => x.PolOrderID).HasColumnType("Int");
        e.Property(x => x.CarModelID).HasColumnType("Int");
        e.Property(x => x.CarYear).HasColumnType("Int");
        e.Property(x => x.ChsNo).HasColumnType("VarChar(50)");
        e.Property(x => x.EgnNo).HasColumnType("VarChar(50)");
        e.Property(x => x.Licno).HasColumnType("VarChar(30)");
        e.Property(x => x.CarProvID).HasColumnType("Int");
        e.Property(x => x.CarLicno).HasColumnType("VarChar(30)");
        e.Property(x => x.PolicyCTP).HasColumnType("Bit");
        e.Property(x => x.Mt_PremNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_PremDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_PremWtax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_PremTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_PremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_BodilyDrivCount).HasColumnType("SmallInt");
        e.Property(x => x.Mt_BodilyDrivCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_BodilyPassCount).HasColumnType("SmallInt");
        e.Property(x => x.Mt_BodilyPassCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_TempDrivPers).HasColumnType("SmallInt");
        e.Property(x => x.Mt_TempDrivCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_TempPassPers).HasColumnType("SmallInt");
        e.Property(x => x.Mt_TempPassCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_MedicalPers).HasColumnType("SmallInt");
        e.Property(x => x.Mt_MedicalBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_MedicalPassPers).HasColumnType("SmallInt");
        e.Property(x => x.Mt_MedicalPassBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_BailBondIns).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_RenovType).HasColumnType("NChar(1)");
        e.Property(x => x.Mt_OwnDamage).HasColumnType("NVarChar(250)");
        e.Property(x => x.Mt_OwnAmtDeduc).HasColumnType("NVarChar(250)");
        e.Property(x => x.Mt_FireTheft).HasColumnType("NVarChar(250)");
        e.Property(x => x.Mt_Flood).HasColumnType("NVarChar(250)");
        e.Property(x => x.Mt_Terrorism).HasColumnType("NVarChar(250)");
        e.Property(x => x.Mt_Accessories).HasColumnType("NVarChar(250)");
        e.Property(x => x.Mt_ThirdBodilyPers).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_ThirdBodilyAccid).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_ThirdCtpl).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Mt_ThirdAmtDeduc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_PremNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_PremDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_PremWtax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_PremTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_PremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_DriverNum).HasColumnType("SmallInt");
        e.Property(x => x.Cp_DriverLow).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_DriverHigh).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_PassNum).HasColumnType("SmallInt");
        e.Property(x => x.Cp_PassLow).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_PassHigh).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Cp_DeathOver).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CarCC).HasColumnType("VarChar(10)");
        e.Property(x => x.CarColor).HasColumnType("VarChar(20)");
        e.Property(x => x.CarGvw).HasColumnType("VarChar(10)");
        e.Property(x => x.CarFuel).HasColumnType("VarChar(30)");
        e.Property(x => x.CarSea).HasColumnType("VarChar(10)");
        e.Property(x => x.DriverSpecify).HasColumnType("Char(1)");
        e.Property(x => x.DriverName1).HasColumnType("VarChar(100)");
        e.Property(x => x.DriverLiceno1).HasColumnType("VarChar(30)");
        e.Property(x => x.DriverBirthday1).HasColumnType("Date");
        e.Property(x => x.DriverLiceRecDate1).HasColumnType("Date");
        e.Property(x => x.DriverLiceExpDate1).HasColumnType("Date");
        e.Property(x => x.DriverName2).HasColumnType("VarChar(100)");
        e.Property(x => x.DriverLiceno2).HasColumnType("VarChar(30)");
        e.Property(x => x.DriverBirthday2).HasColumnType("Date");
        e.Property(x => x.DriverLiceRecDate2).HasColumnType("Date");
        e.Property(x => x.DriverLiceExpDate2).HasColumnType("Date");
        e.HasOne(x => x.CarBrandModel).WithMany(x => x.PolOrderMotors).HasForeignKey(x => x.CarModelID).HasPrincipalKey(x => x.CarModelID).OnDelete(DeleteBehavior.NoAction);
    }
}
