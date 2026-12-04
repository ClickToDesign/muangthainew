using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CarProvinceConfiguration : IEntityTypeConfiguration<CarProvince>
{
    public void Configure(EntityTypeBuilder<CarProvince> e)
    {
        e.ToTable("CarProvince", "dbo");
        e.HasKey(x => x.CarProvID);
        e.Property(x => x.CarProvID).ValueGeneratedOnAdd();
        e.Property(x => x.CarProvID).HasColumnType("Int");
        e.Property(x => x.CarProvAlias).HasColumnType("VarChar(3)");
        e.Property(x => x.CarProvName).HasColumnType("VarChar(50)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.CarProvinces).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
