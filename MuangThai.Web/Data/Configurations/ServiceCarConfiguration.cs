using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class ServiceCarConfiguration : IEntityTypeConfiguration<ServiceCar>
{
    public void Configure(EntityTypeBuilder<ServiceCar> e)
    {
        e.ToTable("ServiceCar", "dbo");
        e.HasKey(x => x.DocID);
        e.Property(x => x.DocID).ValueGeneratedNever();
        e.Property(x => x.DocID).HasColumnType("Int");
        e.Property(x => x.ServID).HasColumnType("Int");
        e.Property(x => x.Licno).HasColumnType("VarChar(30)");
        e.Property(x => x.CostAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PriceAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DepositAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BalanceAmount).HasColumnType("Decimal(18,2)");
    }
}
