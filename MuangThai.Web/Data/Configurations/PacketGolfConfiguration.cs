using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PacketGolfConfiguration : IEntityTypeConfiguration<PacketGolf>
{
    public void Configure(EntityTypeBuilder<PacketGolf> e)
    {
        e.ToTable("PacketGolf", "dbo");
        e.HasKey(x => x.PackCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PackCode).ValueGeneratedNever();
        e.Property(x => x.PackCode).HasColumnType("VarChar(20)");
        e.Property(x => x.HoleGroup).HasColumnType("Money");
        e.Property(x => x.HoleOther).HasColumnType("Money");
        e.Property(x => x.GolfPiece).HasColumnType("Money");
        e.Property(x => x.GolfAccident).HasColumnType("Money");
        e.Property(x => x.Third).HasColumnType("Money");
        e.Property(x => x.Personal).HasColumnType("Money");
        e.HasOne(x => x.PacketPolType).WithMany(x => x.PacketGolf).HasForeignKey(x => x.PackCode).HasPrincipalKey(x => x.PackCode).OnDelete(DeleteBehavior.NoAction);
    }
}
