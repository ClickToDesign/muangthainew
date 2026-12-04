using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class QuotationConfiguration : IEntityTypeConfiguration<Quotation>
{
    public void Configure(EntityTypeBuilder<Quotation> e)
    {
        e.ToTable("Quotation", "dbo");
        e.HasKey(x => x.QuotID);
        e.Property(x => x.QuotID).ValueGeneratedOnAdd();
        e.Property(x => x.QuotID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.PolTypeID).HasColumnType("Int");
        e.Property(x => x.PolTypeCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PolTypeName).HasColumnType("VarChar(250)");
        e.Property(x => x.InsureID).HasColumnType("Int");
        e.Property(x => x.InsureCode).HasColumnType("VarChar(20)");
        e.Property(x => x.InsureName).HasColumnType("VarChar(250)");
        e.Property(x => x.BrokerPayID).HasColumnType("Int");
        e.Property(x => x.BrokerPayCode).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerPayName).HasColumnType("VarChar(250)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.AgentID).HasColumnType("Int");
        e.Property(x => x.AgentCode).HasColumnType("VarChar(20)");
        e.Property(x => x.AgentName).HasColumnType("VarChar(250)");
        e.Property(x => x.BodilyDrivCount).HasColumnType("Int");
        e.Property(x => x.BodilyDrivCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BodilyPassCount).HasColumnType("Int");
        e.Property(x => x.BodilyPassCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TempDrivPers).HasColumnType("Int");
        e.Property(x => x.TempDrivBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TempPassPers).HasColumnType("Int");
        e.Property(x => x.TempPassBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MedicalPers).HasColumnType("Int");
        e.Property(x => x.MedicalBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MedicalPassPers).HasColumnType("Int");
        e.Property(x => x.MedicalPassBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BailBondIns).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RenovType).HasColumnType("VarChar(1)");
        e.Property(x => x.SumInsure).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OwnDamage).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OwnAmtDeduc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.FireTheft).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdBodilyPers).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdBodilyAccid).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdCtpl).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdAmtDeduc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotPremNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotPremDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotPremWTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotPremTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotPremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotDiscStmPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotDiscStmBath).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotDiscPremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompPremNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompPremDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompPremWTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompPremTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompPremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompDiscStmPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompDiscStmBath).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompDiscPremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MotCompPremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Beneficiary).HasColumnType("VarChar(100)");
        e.Property(x => x.CompAgentExcRateBath).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompAgentExcRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompAgentRateBath).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompAgentRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompTaxCommBath).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CompTaxCommPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MoAgentExcRateBath).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MoAgentExcRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MoAgentRateBath).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MoAgentRatePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MoTaxCommBath).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MoTaxCommPerc).HasColumnType("Decimal(18,2)");
        e.HasOne(x => x.Policy).WithMany(x => x.Quotations).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
