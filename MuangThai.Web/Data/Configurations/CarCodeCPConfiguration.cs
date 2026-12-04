using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CarCodeCPConfiguration : IEntityTypeConfiguration<CarCodeCP>
{
    public void Configure(EntityTypeBuilder<CarCodeCP> e)
    {
        e.ToTable("CarCodeCP", "dbo");
        e.HasKey(x => x.MotorCpID);
        e.Property(x => x.MotorCpID).ValueGeneratedOnAdd();
        e.Property(x => x.MotorCpID).HasColumnType("Int");
        e.Property(x => x.MotorCpCode).HasColumnType("VarChar(10)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CarBodyID).HasColumnType("Int");
        e.Property(x => x.CarType).HasColumnType("VarChar(250)");
        e.Property(x => x.CarUse).HasColumnType("VarChar(500)");
        e.Property(x => x.PremNet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremDty).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremWtax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremTax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PremStm).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DriverNum).HasColumnType("SmallInt");
        e.Property(x => x.DriverLow).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DriverHigh).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PassNum).HasColumnType("SmallInt");
        e.Property(x => x.PassLow).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PassHigh).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DeathOver).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.CarCodeCPs).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.CarBody).WithMany(x => x.CarCodeCPs).HasForeignKey(x => x.CarBodyID).HasPrincipalKey(x => x.CarBodyID).OnDelete(DeleteBehavior.NoAction);
    }
}
