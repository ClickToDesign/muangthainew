using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> e)
    {
        e.ToTable("Service", "dbo");
        e.HasKey(x => x.ServID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.ServID).ValueGeneratedNever();
        e.Property(x => x.ServID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.ServDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.ServDate).HasColumnType("DateTime");
        e.Property(x => x.CustType).HasColumnType("Char(1)");
        e.Property(x => x.CustCode).HasColumnType("VarChar(20)");
        e.Property(x => x.Prefix).HasColumnType("VarChar(10)");
        e.Property(x => x.Name).HasColumnType("VarChar(100)");
        e.Property(x => x.Address).HasColumnType("VarChar(70)");
        e.Property(x => x.Tambon).HasColumnType("VarChar(50)");
        e.Property(x => x.Amphur).HasColumnType("VarChar(50)");
        e.Property(x => x.Provin).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.Remark).HasColumnType("NChar(10)");
        e.Property(x => x.CostAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PriceAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DepositAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BalanceAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserAddCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserAddDate).HasColumnType("DateTime");
        e.Property(x => x.UserEditCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserEditDate).HasColumnType("DateTime");
        e.Property(x => x.DateExpTaxCar).HasColumnType("DateTime");
    }
}
