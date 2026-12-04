using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class WB_ContactConfiguration : IEntityTypeConfiguration<WB_Contact>
{
    public void Configure(EntityTypeBuilder<WB_Contact> e)
    {
        e.ToTable("WB_Contact", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.CompName).HasColumnType("NVarChar(150)");
        e.Property(x => x.Address_1).HasColumnType("NVarChar(150)");
        e.Property(x => x.Address_2).HasColumnType("NVarChar(150)");
        e.Property(x => x.Telephone).HasColumnType("NVarChar(150)");
        e.Property(x => x.Email).HasColumnType("NVarChar(250)");
        e.Property(x => x.OfficeTime_1).HasColumnType("NVarChar(150)");
        e.Property(x => x.OfficeTime_2).HasColumnType("NVarChar(150)");
        e.Property(x => x.Latitude).HasColumnType("NVarChar(150)");
        e.Property(x => x.Longitude).HasColumnType("NVarChar(150)");
    }
}
