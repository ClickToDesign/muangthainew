using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DebCardPolicyConfiguration : IEntityTypeConfiguration<DebCardPolicy>
{
    public void Configure(EntityTypeBuilder<DebCardPolicy> e)
    {
        e.ToTable("DebCardPolicy", "dbo");
        e.HasKey(x => x.DebPolID);
        e.Property(x => x.DebPolID).ValueGeneratedNever();
        e.Property(x => x.DebPolID).HasColumnType("Int");
        e.Property(x => x.DebCardID).HasColumnType("Int");
        e.Property(x => x.CustCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CustName).HasColumnType("VarChar(100)");
        e.Property(x => x.PrmNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PrmStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PaymCount).HasColumnType("SmallInt");
        e.Property(x => x.PaymDay).HasColumnType("SmallInt");
        e.Property(x => x.PolType).HasColumnType("Char(1)");
        e.Property(x => x.PolID).HasColumnType("Int");
    }
}
