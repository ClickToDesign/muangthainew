using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PacketPolTypeConfiguration : IEntityTypeConfiguration<PacketPolType>
{
    public void Configure(EntityTypeBuilder<PacketPolType> e)
    {
        e.ToTable("PacketPolType", "dbo");
        e.HasKey(x => x.PackCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PackCode).ValueGeneratedNever();
        e.Property(x => x.PackCode).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PolTypeCode).HasColumnType("VarChar(10)");
        e.Property(x => x.InsuerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.MotCode).HasColumnType("VarChar(5)");
        e.Property(x => x.PlanName).HasColumnType("VarChar(50)");
        e.Property(x => x.PrmNet).HasColumnType("Money");
        e.Property(x => x.PrmDty).HasColumnType("Money");
        e.Property(x => x.WTax).HasColumnType("Float");
        e.Property(x => x.PrmTax).HasColumnType("Money");
        e.Property(x => x.PrmStm).HasColumnType("Money");
    }
}
