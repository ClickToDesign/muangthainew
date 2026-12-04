using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PacketAccidentConfiguration : IEntityTypeConfiguration<PacketAccident>
{
    public void Configure(EntityTypeBuilder<PacketAccident> e)
    {
        e.ToTable("PacketAccident", "dbo");
        e.HasKey(x => x.PackCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PackCode).ValueGeneratedNever();
        e.Property(x => x.PackCode).HasColumnType("VarChar(20)");
        e.Property(x => x.LossOfLife1).HasColumnType("Money");
        e.Property(x => x.LossOfLife2).HasColumnType("Money");
        e.Property(x => x.TotalDisMax).HasColumnType("Money");
        e.Property(x => x.TotalDisSum).HasColumnType("Money");
        e.Property(x => x.PartialDisMax).HasColumnType("Money");
        e.Property(x => x.PartialDisSum).HasColumnType("Money");
        e.Property(x => x.MedicalSum).HasColumnType("Money");
        e.Property(x => x.DrivingSum).HasColumnType("Money");
        e.Property(x => x.TravelingSum).HasColumnType("Money");
        e.Property(x => x.PlayingSum).HasColumnType("Money");
        e.Property(x => x.StrikeSum).HasColumnType("Money");
        e.Property(x => x.WarSum).HasColumnType("Money");
        e.HasOne(x => x.PacketPolType).WithMany(x => x.PacketAccident).HasForeignKey(x => x.PackCode).HasPrincipalKey(x => x.PackCode).OnDelete(DeleteBehavior.NoAction);
    }
}
