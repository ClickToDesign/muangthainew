using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyTRDConfiguration : IEntityTypeConfiguration<PolicyTRD>
{
    public void Configure(EntityTypeBuilder<PolicyTRD> e)
    {
        e.ToTable("PolicyTRD", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.DocType).HasColumnType("Char(1)");
        e.Property(x => x.Passed).HasColumnType("Char(1)");
        e.Property(x => x.Count).HasColumnType("VarChar(5)");
        e.Property(x => x.Description).HasColumnType("Text");
        e.Property(x => x.ItemDescription).HasColumnType("Text");
        e.Property(x => x.NetInspection).HasColumnType("Money");
        e.Property(x => x.TypeVat).HasColumnType("Char(1)");
        e.Property(x => x.PrmInspection).HasColumnType("Money");
        e.Property(x => x.VatRate).HasColumnType("Money");
        e.Property(x => x.VatBaht).HasColumnType("Money");
        e.Property(x => x.PrmNetInspection).HasColumnType("Money");
        e.Property(x => x.ServiceChartInspection).HasColumnType("Money");
        e.Property(x => x.CarPrmTax).HasColumnType("Money");
        e.Property(x => x.AdjustTax).HasColumnType("Money");
        e.Property(x => x.TotalAmount).HasColumnType("Money");
        e.Property(x => x.TypeCar).HasColumnType("VarChar(10)");
        e.Property(x => x.SizeCar).HasColumnType("VarChar(20)");
        e.Property(x => x.DateExpTax).HasColumnType("DateTime");
        e.Property(x => x.TrDuty).HasColumnType("Money");
        e.Property(x => x.TrTranferDuty).HasColumnType("Money");
        e.Property(x => x.TrContribute).HasColumnType("Money");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyTRDs).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
