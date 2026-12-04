using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CarBrandModelConfiguration : IEntityTypeConfiguration<CarBrandModel>
{
    public void Configure(EntityTypeBuilder<CarBrandModel> e)
    {
        e.ToTable("CarBrandModel", "dbo");
        e.HasKey(x => x.CarModelID);
        e.Property(x => x.CarModelID).ValueGeneratedOnAdd();
        e.Property(x => x.CarModelID).HasColumnType("Int");
        e.Property(x => x.CarBrandID).HasColumnType("Int");
        e.Property(x => x.CarModelCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CarModelName).HasColumnType("VarChar(50)");
        e.Property(x => x.MotorCpID).HasColumnType("Int");
        e.Property(x => x.MotorMtID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.CarBrand).WithMany(x => x.CarBrandModels).HasForeignKey(x => x.CarBrandID).HasPrincipalKey(x => x.CarBrandID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.CarCodeCP).WithMany(x => x.CarBrandModels).HasForeignKey(x => x.MotorCpID).HasPrincipalKey(x => x.MotorCpID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.CarCodeMT).WithMany(x => x.CarBrandModels).HasForeignKey(x => x.MotorMtID).HasPrincipalKey(x => x.MotorMtID).OnDelete(DeleteBehavior.NoAction);
    }
}
