using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class MT_DistrictConfiguration : IEntityTypeConfiguration<MT_District>
{
    public void Configure(EntityTypeBuilder<MT_District> e)
    {
        e.ToTable("MT_District", "dbo");
        e.HasKey(x => x.DistID);
        e.Property(x => x.DistID).ValueGeneratedNever();
        e.Property(x => x.DistID).HasColumnType("Int");
        e.Property(x => x.DistNameTH).HasColumnType("NVarChar(150)");
        e.Property(x => x.DistNameEN).HasColumnType("NVarChar(150)");
        e.Property(x => x.AmpID).HasColumnType("Int");
        e.Property(x => x.ProvID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
    }
}
