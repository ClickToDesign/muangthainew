using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CarBrandConfiguration : IEntityTypeConfiguration<CarBrand>
{
    public void Configure(EntityTypeBuilder<CarBrand> e)
    {
        e.ToTable("CarBrand", "dbo");
        e.HasKey(x => x.CarBrandID);
        e.Property(x => x.CarBrandID).ValueGeneratedOnAdd();
        e.Property(x => x.CarBrandID).HasColumnType("Int");
        e.Property(x => x.CarBrandCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CarBrandName).HasColumnType("VarChar(50)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
    }
}
