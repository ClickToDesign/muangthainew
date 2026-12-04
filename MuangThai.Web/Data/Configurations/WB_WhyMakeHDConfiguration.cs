using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class WB_WhyMakeHDConfiguration : IEntityTypeConfiguration<WB_WhyMakeHD>
{
    public void Configure(EntityTypeBuilder<WB_WhyMakeHD> e)
    {
        e.ToTable("WB_WhyMakeHD", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedNever();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.TextNormal).HasColumnType("NVarChar(150)");
        e.Property(x => x.TextLarge).HasColumnType("NVarChar(150)");
    }
}
