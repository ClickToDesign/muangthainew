using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyMotorFleetConfiguration : IEntityTypeConfiguration<PolicyMotorFleet>
{
    public void Configure(EntityTypeBuilder<PolicyMotorFleet> e)
    {
        e.ToTable("PolicyMotorFleet", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.MotCode).HasColumnType("VarChar(5)");
        e.Property(x => x.CarBrand).HasColumnType("VarChar(50)");
        e.Property(x => x.CarModel).HasColumnType("VarChar(50)");
        e.Property(x => x.Licno).HasColumnType("VarChar(30)");
        e.Property(x => x.CarProvID).HasColumnType("Int");
        e.Property(x => x.CarLicno).HasColumnType("VarChar(30)");
        e.Property(x => x.ModelYearEn).HasColumnType("VarChar(4)");
        e.Property(x => x.ModelYearTh).HasColumnType("VarChar(4)");
        e.Property(x => x.ModelYearCount).HasColumnType("VarChar(4)");
        e.Property(x => x.ChsNo).HasColumnType("VarChar(50)");
        e.Property(x => x.EgnNo).HasColumnType("VarChar(50)");
        e.Property(x => x.NumCC).HasColumnType("VarChar(10)");
        e.Property(x => x.NumGvw).HasColumnType("VarChar(10)");
        e.Property(x => x.NumSea).HasColumnType("VarChar(10)");
        e.Property(x => x.Fuel).HasColumnType("VarChar(50)");
        e.Property(x => x.GasNo).HasColumnType("VarChar(50)");
        e.Property(x => x.CarColor).HasColumnType("VarChar(30)");
        e.Property(x => x.DriverSpecify).HasColumnType("Char(1)");
        e.Property(x => x.DriverName1).HasColumnType("VarChar(250)");
        e.Property(x => x.DriverAge1).HasColumnType("VarChar(3)");
        e.Property(x => x.DriverBirthDay1).HasColumnType("Date");
        e.Property(x => x.DriverIDCard1).HasColumnType("VarChar(20)");
        e.Property(x => x.DriverLiceNo1).HasColumnType("VarChar(30)");
        e.Property(x => x.DriverWork1).HasColumnType("VarChar(30)");
        e.Property(x => x.DriverIssueDate1).HasColumnType("Date");
        e.Property(x => x.DriverExpireDate1).HasColumnType("Date");
        e.Property(x => x.DriverName2).HasColumnType("VarChar(250)");
        e.Property(x => x.DriverAge2).HasColumnType("VarChar(3)");
        e.Property(x => x.DriverBirthDay2).HasColumnType("Date");
        e.Property(x => x.DriverIDCard2).HasColumnType("VarChar(20)");
        e.Property(x => x.DriverLiceNo2).HasColumnType("VarChar(30)");
        e.Property(x => x.DriverWork2).HasColumnType("VarChar(30)");
        e.Property(x => x.DriverIssueDate2).HasColumnType("Date");
        e.Property(x => x.DriverExpireDate2).HasColumnType("Date");
        e.Property(x => x.PrmNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PrmDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.WTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PrmTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PrmStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.InspectStation).HasColumnType("Char(1)");
        e.Property(x => x.InspectStatus).HasColumnType("Char(1)");
        e.Property(x => x.CarRegisDate).HasColumnType("Date");
        e.Property(x => x.CarTaxLastDate).HasColumnType("Date");
        e.Property(x => x.CarPrice).HasColumnType("Decimal(18,2)");
    }
}
