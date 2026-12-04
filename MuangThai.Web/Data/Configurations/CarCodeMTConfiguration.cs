using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CarCodeMTConfiguration : IEntityTypeConfiguration<CarCodeMT>
{
    public void Configure(EntityTypeBuilder<CarCodeMT> e)
    {
        e.ToTable("CarCodeMT", "dbo");
        e.HasKey(x => x.MotorMtID);
        e.Property(x => x.MotorMtID).ValueGeneratedOnAdd();
        e.Property(x => x.MotorMtID).HasColumnType("Int");
        e.Property(x => x.MotorMtCode).HasColumnType("VarChar(10)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CarBodyID).HasColumnType("Int");
        e.Property(x => x.CarType).HasColumnType("VarChar(250)");
        e.Property(x => x.CarUse).HasColumnType("VarChar(500)");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.CarCodeMTs).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.CarBody).WithMany(x => x.CarCodeMTs).HasForeignKey(x => x.CarBodyID).HasPrincipalKey(x => x.CarBodyID).OnDelete(DeleteBehavior.NoAction);
    }
}
