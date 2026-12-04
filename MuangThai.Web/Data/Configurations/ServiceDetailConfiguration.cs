using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class ServiceDetailConfiguration : IEntityTypeConfiguration<ServiceDetail>
{
    public void Configure(EntityTypeBuilder<ServiceDetail> e)
    {
        e.ToTable("ServiceDetail", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.DocID).HasColumnType("Int");
        e.Property(x => x.ServCode).HasColumnType("VarChar(10)");
        e.Property(x => x.ServName).HasColumnType("VarChar(150)");
        e.Property(x => x.CostRate).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PriceRate).HasColumnType("Decimal(18,2)");
    }
}
