using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class OrderStatusConfiguration : IEntityTypeConfiguration<OrderStatus>
{
    public void Configure(EntityTypeBuilder<OrderStatus> e)
    {
        e.ToTable("OrderStatus", "dbo");
        e.HasKey(x => new { x.BrokerID, x.StatusCode });
        e.Property(x => x.BrokerID).ValueGeneratedNever();
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.StatusCode).ValueGeneratedNever();
        e.Property(x => x.StatusCode).HasColumnType("Char(1)");
        e.Property(x => x.StatusName).HasColumnType("VarChar(50)");
    }
}
