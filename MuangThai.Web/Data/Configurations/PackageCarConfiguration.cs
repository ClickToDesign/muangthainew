using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PackageCarConfiguration : IEntityTypeConfiguration<PackageCar>
{
    public void Configure(EntityTypeBuilder<PackageCar> e)
    {
        e.ToTable("PackageCar", "dbo");
        e.HasKey(x => new { x.PackageID, x.CarModelID });
        e.Property(x => x.PackageID).ValueGeneratedNever();
        e.Property(x => x.PackageID).HasColumnType("Int");
        e.Property(x => x.CarModelID).ValueGeneratedNever();
        e.Property(x => x.CarModelID).HasColumnType("Int");
        e.HasOne(x => x.CarBrandModel).WithMany(x => x.PackageCars).HasForeignKey(x => x.CarModelID).HasPrincipalKey(x => x.CarModelID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.PackagePolType).WithMany(x => x.PackageCars).HasForeignKey(x => x.PackageID).HasPrincipalKey(x => x.PackageID).OnDelete(DeleteBehavior.NoAction);
    }
}
