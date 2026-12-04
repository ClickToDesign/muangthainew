using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class MT_ProvinceConfiguration : IEntityTypeConfiguration<MT_Province>
{
    public void Configure(EntityTypeBuilder<MT_Province> e)
    {
        e.ToTable("MT_Province", "dbo");
        e.HasKey(x => x.ProvID);
        e.Property(x => x.ProvID).ValueGeneratedOnAdd();
        e.Property(x => x.ProvID).HasColumnType("Int");
        e.Property(x => x.ProvNameTH).HasColumnType("NVarChar(150)");
        e.Property(x => x.ProvNameEN).HasColumnType("NVarChar(150)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
    }
}
