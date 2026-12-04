using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PacketHealthConfiguration : IEntityTypeConfiguration<PacketHealth>
{
    public void Configure(EntityTypeBuilder<PacketHealth> e)
    {
        e.ToTable("PacketHealth", "dbo");
        e.HasKey(x => x.PackCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PackCode).ValueGeneratedNever();
        e.Property(x => x.PackCode).HasColumnType("VarChar(20)");
        e.Property(x => x.DailyRoom).HasColumnType("Money");
        e.Property(x => x.GeneralExp).HasColumnType("Money");
        e.Property(x => x.SurgicalFee).HasColumnType("Money");
        e.Property(x => x.DoctorVisit).HasColumnType("Money");
        e.Property(x => x.ConsultFee).HasColumnType("Money");
        e.Property(x => x.DueAccident).HasColumnType("Money");
        e.Property(x => x.DueSickness).HasColumnType("Money");
        e.Property(x => x.DentalCare).HasColumnType("Money");
        e.Property(x => x.Additional1).HasColumnType("Money");
        e.Property(x => x.Additional2).HasColumnType("Money");
        e.HasOne(x => x.PacketPolType).WithMany(x => x.PacketHealth).HasForeignKey(x => x.PackCode).HasPrincipalKey(x => x.PackCode).OnDelete(DeleteBehavior.NoAction);
    }
}
