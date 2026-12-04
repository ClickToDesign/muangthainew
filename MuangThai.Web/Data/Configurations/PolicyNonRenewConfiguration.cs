using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonRenewConfiguration : IEntityTypeConfiguration<PolicyNonRenew>
{
    public void Configure(EntityTypeBuilder<PolicyNonRenew> e)
    {
        e.ToTable("PolicyNonRenew", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.RwInsureID).HasColumnType("Int");
        e.Property(x => x.RwInsureName).HasColumnType("VarChar(250)");
        e.Property(x => x.RwPolTypeID).HasColumnType("Int");
        e.Property(x => x.RwPolTypeName).HasColumnType("VarChar(250)");
        e.Property(x => x.RwPrmNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPrmDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwWTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPrmTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPrmStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCoPrmNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCoPrmDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCoWTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCoPrmTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCoPrmStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCustRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCustRateBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCustReceipt).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentRateBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentExcessPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentExcessBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentReceipt).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayRateBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayExcessPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayExcessBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayReceipt).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCommRecProf).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCoSumInsure).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCoProportion).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCoSumTotal).HasColumnType("Decimal(18,2)");
        e.HasOne(x => x.Insure).WithMany(x => x.PolicyNonRenews).HasForeignKey(x => x.RwInsureID).HasPrincipalKey(x => x.InsureID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyNonRenews).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.PolicyType).WithMany(x => x.PolicyNonRenews).HasForeignKey(x => x.RwPolTypeID).HasPrincipalKey(x => x.PolTypeID).OnDelete(DeleteBehavior.NoAction);
    }
}
