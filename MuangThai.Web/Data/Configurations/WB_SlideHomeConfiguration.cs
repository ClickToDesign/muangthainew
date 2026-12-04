using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class WB_SlideHomeConfiguration : IEntityTypeConfiguration<WB_SlideHome>
{
    public void Configure(EntityTypeBuilder<WB_SlideHome> e)
    {
        e.ToTable("WB_SlideHome", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.SlideHeadText_1).HasColumnType("NVarChar(150)");
        e.Property(x => x.SlideHeadText_2).HasColumnType("NVarChar(150)");
        e.Property(x => x.SlideDetailText_1).HasColumnType("NVarChar(150)");
        e.Property(x => x.SlideDetailText_2).HasColumnType("NVarChar(150)");
        e.Property(x => x.SlidePic).HasColumnType("NVarChar(250)");
    }
}
