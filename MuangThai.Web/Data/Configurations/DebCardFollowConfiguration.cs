using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DebCardFollowConfiguration : IEntityTypeConfiguration<DebCardFollow>
{
    public void Configure(EntityTypeBuilder<DebCardFollow> e)
    {
        e.ToTable("DebCardFollow", "dbo");
        e.HasKey(x => x.DebFollowID);
        e.Property(x => x.DebFollowID).ValueGeneratedOnAdd();
        e.Property(x => x.DebFollowID).HasColumnType("Int");
        e.Property(x => x.DebCardID).HasColumnType("Int");
        e.Property(x => x.FollowDate).HasColumnType("Date");
        e.Property(x => x.FollowTime).HasColumnType("VarChar(10)");
        e.Property(x => x.FollowDetail).HasColumnType("Text");
        e.HasOne(x => x.DebtorCard).WithMany(x => x.DebCardFollows).HasForeignKey(x => x.DebCardID).HasPrincipalKey(x => x.DebCardID).OnDelete(DeleteBehavior.NoAction);
    }
}
