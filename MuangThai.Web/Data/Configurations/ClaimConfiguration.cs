using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class ClaimConfiguration : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> e)
    {
        e.ToTable("Claim", "dbo");
        e.HasKey(x => x.ClaimID);
        e.Property(x => x.ClaimID).ValueGeneratedOnAdd();
        e.Property(x => x.ClaimID).HasColumnType("Int");
        e.Property(x => x.ClaimDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.ClaimCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.PolCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PolTypeID).HasColumnType("Int");
        e.Property(x => x.PolTypeCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PolTypeName).HasColumnType("VarChar(250)");
        e.Property(x => x.PolGroupID).HasColumnType("Char(1)");
        e.Property(x => x.CoCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CustID).HasColumnType("Int");
        e.Property(x => x.CustCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CustName).HasColumnType("VarChar(250)");
        e.Property(x => x.InsureID).HasColumnType("Int");
        e.Property(x => x.InsureCode).HasColumnType("VarChar(20)");
        e.Property(x => x.InsureName).HasColumnType("VarChar(250)");
        e.Property(x => x.TranDate).HasColumnType("DateTime");
        e.Property(x => x.DteEff).HasColumnType("DateTime");
        e.Property(x => x.DteExr).HasColumnType("DateTime");
        e.Property(x => x.DteNotified).HasColumnType("DateTime");
        e.Property(x => x.DteAcciden).HasColumnType("DateTime");
        e.Property(x => x.DteChqReceive).HasColumnType("DateTime");
        e.Property(x => x.DteChqPay).HasColumnType("DateTime");
        e.Property(x => x.Appraisal).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RealPrice).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Reserve).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Deductible).HasColumnType("Decimal(18,2)");
        e.Property(x => x.SettleClaim).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CoinsNo).HasColumnType("VarChar(20)");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.Accidence).HasColumnType("Text");
        e.Property(x => x.Loss).HasColumnType("Text");
        e.Property(x => x.Asset).HasColumnType("Text");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.CreateName).HasColumnType("VarChar(250)");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateName).HasColumnType("VarChar(250)");
        e.HasOne(x => x.Broker).WithMany(x => x.Claims).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
