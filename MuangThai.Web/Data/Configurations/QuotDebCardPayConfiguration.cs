using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class QuotDebCardPayConfiguration : IEntityTypeConfiguration<QuotDebCardPay>
{
    public void Configure(EntityTypeBuilder<QuotDebCardPay> e)
    {
        e.ToTable("QuotDebCardPay", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.PolType).HasColumnType("Char(1)");
        e.Property(x => x.PaymItem).HasColumnType("Int");
        e.Property(x => x.PaymDate).HasColumnType("DateTime");
        e.Property(x => x.RecDate).HasColumnType("DateTime");
        e.Property(x => x.PaymAmount).HasColumnType("Money");
        e.Property(x => x.RecAmount).HasColumnType("Money");
        e.Property(x => x.AccAmount).HasColumnType("Money");
        e.Property(x => x.BalAmount).HasColumnType("Money");
        e.Property(x => x.PaymStatus).HasColumnType("Char(1)");
        e.Property(x => x.RefDoc).HasColumnType("VarChar(20)");
    }
}
