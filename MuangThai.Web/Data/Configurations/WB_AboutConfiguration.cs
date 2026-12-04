using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class WB_AboutConfiguration : IEntityTypeConfiguration<WB_About>
{
    public void Configure(EntityTypeBuilder<WB_About> e)
    {
        e.ToTable("WB_About", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.AboutDetail).HasColumnType("Text");
        e.Property(x => x.AboutPic).HasColumnType("NVarChar(250)");
    }
}
