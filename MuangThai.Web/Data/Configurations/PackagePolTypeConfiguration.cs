using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PackagePolTypeConfiguration : IEntityTypeConfiguration<PackagePolType>
{
    public void Configure(EntityTypeBuilder<PackagePolType> e)
    {
        e.ToTable("PackagePolType", "dbo");
        e.HasKey(x => x.PackageID);
        e.Property(x => x.PackageID).ValueGeneratedOnAdd();
        e.Property(x => x.PackageID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.PackageName).HasColumnType("VarChar(250)");
        e.Property(x => x.PremType).HasColumnType("Char(1)");
        e.Property(x => x.InsureID).HasColumnType("Int");
        e.Property(x => x.PolTypeID).HasColumnType("Int");
        e.Property(x => x.StartDate).HasColumnType("DateTime");
        e.Property(x => x.EndDate).HasColumnType("DateTime");
        e.Property(x => x.SumInsureMin).HasColumnType("Decimal(18,2)");
        e.Property(x => x.SumInsureMax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremWtax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Discount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DiscType).HasColumnType("Char(1)");
        e.Property(x => x.DiscDetail).HasColumnType("VarChar(250)");
        e.Property(x => x.Giveaway).HasColumnType("VarChar(250)");
        e.Property(x => x.Year).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.Property(x => x.AgentID).HasColumnType("Int");
        e.HasOne(x => x.Broker).WithMany(x => x.PackagePolTypes).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Insure).WithMany(x => x.PackagePolTypes).HasForeignKey(x => x.InsureID).HasPrincipalKey(x => x.InsureID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.PolicyType).WithMany(x => x.PackagePolTypes).HasForeignKey(x => x.PolTypeID).HasPrincipalKey(x => x.PolTypeID).OnDelete(DeleteBehavior.NoAction);
    }
}
