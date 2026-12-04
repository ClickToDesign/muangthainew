using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class QuotDebtorCardConfiguration : IEntityTypeConfiguration<QuotDebtorCard>
{
    public void Configure(EntityTypeBuilder<QuotDebtorCard> e)
    {
        e.ToTable("QuotDebtorCard", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.InsureCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PolTypeCode).HasColumnType("VarChar(10)");
        e.Property(x => x.PaymCountMot).HasColumnType("SmallInt");
        e.Property(x => x.PaymCountComp).HasColumnType("SmallInt");
        e.Property(x => x.PaymDayMot).HasColumnType("SmallInt");
        e.Property(x => x.PaymDayComp).HasColumnType("SmallInt");
        e.Property(x => x.FeePrec).HasColumnType("Decimal(18,2)");
        e.Property(x => x.FeeBaht).HasColumnType("Decimal(18,2)");
    }
}
