using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CarBodyConfiguration : IEntityTypeConfiguration<CarBody>
{
    public void Configure(EntityTypeBuilder<CarBody> e)
    {
        e.ToTable("CarBody", "dbo");
        e.HasKey(x => x.CarBodyID);
        e.Property(x => x.CarBodyID).ValueGeneratedOnAdd();
        e.Property(x => x.CarBodyID).HasColumnType("Int");
        e.Property(x => x.CarBodyCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CarBodyName).HasColumnType("VarChar(50)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
    }
}
