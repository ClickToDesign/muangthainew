using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class ClaimSubConfiguration : IEntityTypeConfiguration<ClaimSub>
{
    public void Configure(EntityTypeBuilder<ClaimSub> e)
    {
        e.ToTable("ClaimSub", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.ClaimID).HasColumnType("Int");
        e.Property(x => x.Share).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Reserve).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Deduct).HasColumnType("Decimal(18,2)");
        e.Property(x => x.SettleClaim).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CoinsNo).HasColumnType("VarChar(20)");
        e.HasOne(x => x.Claim).WithMany(x => x.ClaimSubs).HasForeignKey(x => x.ClaimID).HasPrincipalKey(x => x.ClaimID).OnDelete(DeleteBehavior.NoAction);
    }
}
