using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class WB_InsureCompanyConfiguration : IEntityTypeConfiguration<WB_InsureCompany>
{
    public void Configure(EntityTypeBuilder<WB_InsureCompany> e)
    {
        e.ToTable("WB_InsureCompany", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.LogoPath).HasColumnType("NVarChar(250)");
        e.Property(x => x.CompName).HasColumnType("NVarChar(250)");
        e.Property(x => x.Url).HasColumnType("NVarChar(250)");
    }
}
