using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PacketTAConfiguration : IEntityTypeConfiguration<PacketTA>
{
    public void Configure(EntityTypeBuilder<PacketTA> e)
    {
        e.ToTable("PacketTA", "dbo");
        e.HasKey(x => x.PackCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PackCode).ValueGeneratedNever();
        e.Property(x => x.PackCode).HasColumnType("VarChar(20)");
        e.Property(x => x.LossOfLifeSum).HasColumnType("Money");
        e.Property(x => x.MedicalSum).HasColumnType("Money");
        e.Property(x => x.TripCancelSum).HasColumnType("Money");
        e.Property(x => x.CurtailSum).HasColumnType("Money");
        e.Property(x => x.HijeckingSum).HasColumnType("Money");
        e.Property(x => x.TravelDelaySum).HasColumnType("Money");
        e.Property(x => x.LossDemageSum).HasColumnType("Money");
        e.Property(x => x.BaggageDelaySum).HasColumnType("Money");
        e.Property(x => x.PersLegalSum).HasColumnType("Money");
        e.Property(x => x.LossOfPassSum).HasColumnType("Money");
        e.Property(x => x.OtherSum).HasColumnType("Money");
        e.HasOne(x => x.PacketPolType).WithMany(x => x.PacketTA).HasForeignKey(x => x.PackCode).HasPrincipalKey(x => x.PackCode).OnDelete(DeleteBehavior.NoAction);
    }
}
