using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyMotorRenewConfiguration : IEntityTypeConfiguration<PolicyMotorRenew>
{
    public void Configure(EntityTypeBuilder<PolicyMotorRenew> e)
    {
        e.ToTable("PolicyMotorRenew", "dbo");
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
        e.Property(x => x.RwCustRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCustRateBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCustReceipt).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentRateBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentExcessPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentExcessBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentIssuePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentIssueBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentOnlinePrec).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentOnlineBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwAgentReceipt).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayRateBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayExcessPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayExcessBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayIssuePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayIssueBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayOnlinePrec).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayOnlineBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPayReceipt).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwCommRecProf).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwRenovType).HasColumnType("VarChar(1)");
        e.Property(x => x.RwSumInsure).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwBailBondIns).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwThirdAmtDeduc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwPremComp).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwExpDateComp).HasColumnType("Date");
        e.Property(x => x.RwCarTaxPrem).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwExpDateTax).HasColumnType("Date");
        e.Property(x => x.RwInspection).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwClameFaultCount).HasColumnType("VarChar(5)");
        e.Property(x => x.RwClameFaultBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RwClameInfallibCount).HasColumnType("VarChar(5)");
        e.Property(x => x.RwClameInfallibBaht).HasColumnType("Decimal(18,2)");
        e.HasOne(x => x.Insure).WithMany(x => x.PolicyMotorRenews).HasForeignKey(x => x.RwInsureID).HasPrincipalKey(x => x.InsureID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyMotorRenews).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.PolicyType).WithMany(x => x.PolicyMotorRenews).HasForeignKey(x => x.RwPolTypeID).HasPrincipalKey(x => x.PolTypeID).OnDelete(DeleteBehavior.NoAction);
    }
}
