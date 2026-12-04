using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class WB_WhyMakeCTConfiguration : IEntityTypeConfiguration<WB_WhyMakeCT>
{
    public void Configure(EntityTypeBuilder<WB_WhyMakeCT> e)
    {
        e.ToTable("WB_WhyMakeCT", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.TextHeader).HasColumnType("NVarChar(30)");
        e.Property(x => x.TextContent).HasColumnType("NVarChar(150)");
        e.Property(x => x.Picture).HasColumnType("NVarChar(250)");
    }
}
