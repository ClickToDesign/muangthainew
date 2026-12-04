using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class ServiceCarDetailConfiguration : IEntityTypeConfiguration<ServiceCarDetail>
{
    public void Configure(EntityTypeBuilder<ServiceCarDetail> e)
    {
        e.ToTable("ServiceCarDetail", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.ServID).HasColumnType("Int");
        e.Property(x => x.Licno).HasColumnType("VarChar(30)");
        e.Property(x => x.ServCode).HasColumnType("VarChar(10)");
        e.Property(x => x.ServName).HasColumnType("VarChar(150)");
        e.Property(x => x.CostRate).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PriceRate).HasColumnType("Decimal(18,2)");
    }
}
