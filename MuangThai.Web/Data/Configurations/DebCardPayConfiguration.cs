using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DebCardPayConfiguration : IEntityTypeConfiguration<DebCardPay>
{
    public void Configure(EntityTypeBuilder<DebCardPay> e)
    {
        e.ToTable("DebCardPay", "dbo");
        e.HasKey(x => x.DebPayID);
        e.Property(x => x.DebPayID).ValueGeneratedOnAdd();
        e.Property(x => x.DebPayID).HasColumnType("Int");
        e.Property(x => x.DebDocID).HasColumnType("Int");
        e.Property(x => x.PaymItem).HasColumnType("Int");
        e.Property(x => x.PaymDate).HasColumnType("DateTime");
        e.Property(x => x.RecDate).HasColumnType("DateTime");
        e.Property(x => x.PaymAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RecAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.AccAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BalAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PaymStatus).HasColumnType("Char(1)");
        e.Property(x => x.PaymPolID).HasColumnType("Int");
        e.Property(x => x.RefDoc).HasColumnType("VarChar(20)");
        e.HasOne(x => x.DebCardPolicy).WithMany(x => x.DebCardPays).HasForeignKey(x => x.DebDocID).HasPrincipalKey(x => x.DebPolID).OnDelete(DeleteBehavior.NoAction);
    }
}
