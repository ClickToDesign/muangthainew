using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class MT_CarProvinceConfiguration : IEntityTypeConfiguration<MT_CarProvince>
{
    public void Configure(EntityTypeBuilder<MT_CarProvince> e)
    {
        e.ToTable("MT_CarProvince", "dbo");
        e.HasKey(x => x.CarProvID);
        e.Property(x => x.CarProvID).ValueGeneratedOnAdd();
        e.Property(x => x.CarProvID).HasColumnType("Int");
        e.Property(x => x.CarProvAlias).HasColumnType("NVarChar(5)");
        e.Property(x => x.CarProvName).HasColumnType("NVarChar(50)");
    }
}
