using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyCompConfiguration : IEntityTypeConfiguration<PolicyComp>
{
    public void Configure(EntityTypeBuilder<PolicyComp> e)
    {
        e.ToTable("PolicyComp", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.MotCode).HasColumnType("VarChar(5)");
        e.Property(x => x.CarBrand).HasColumnType("VarChar(50)");
        e.Property(x => x.CarModel).HasColumnType("VarChar(50)");
        e.Property(x => x.Licno).HasColumnType("VarChar(30)");
        e.Property(x => x.CarProvID).HasColumnType("Int");
        e.Property(x => x.CarLicno).HasColumnType("VarChar(30)");
        e.Property(x => x.ChsNo).HasColumnType("VarChar(50)");
        e.Property(x => x.EgnNo).HasColumnType("VarChar(50)");
        e.Property(x => x.NumCC).HasColumnType("VarChar(10)");
        e.Property(x => x.NumGvw).HasColumnType("VarChar(10)");
        e.Property(x => x.NumSea).HasColumnType("VarChar(10)");
        e.Property(x => x.ModelYearEn).HasColumnType("VarChar(4)");
        e.Property(x => x.ModelYearTh).HasColumnType("VarChar(4)");
        e.Property(x => x.ModelYearCount).HasColumnType("VarChar(4)");
        e.Property(x => x.Fuel).HasColumnType("VarChar(50)");
        e.Property(x => x.GasNo).HasColumnType("VarChar(50)");
        e.Property(x => x.CarColor).HasColumnType("VarChar(30)");
        e.Property(x => x.DrivNum).HasColumnType("Int");
        e.Property(x => x.DrivLow).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DrivHigh).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PassNum).HasColumnType("Int");
        e.Property(x => x.PassLow).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PassHigh).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DeathOver).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CarTaxPrem).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ExpDateTax).HasColumnType("Date");
        e.Property(x => x.InspectionPrem).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TypeVat).HasColumnType("Char(1)");
        e.Property(x => x.PrmInspection).HasColumnType("Decimal(18,2)");
        e.Property(x => x.VatRate).HasColumnType("Decimal(18,2)");
        e.Property(x => x.VatBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PrmNetInspection).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ServiceChartInspection).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OtherInspection).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PrmTotalInspection).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CarRegisDate).HasColumnType("Date");
        e.Property(x => x.CarTaxLastDate).HasColumnType("Date");
    }
}
