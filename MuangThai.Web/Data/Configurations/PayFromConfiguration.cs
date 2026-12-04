using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PayFromConfiguration : IEntityTypeConfiguration<PayFrom>
{
    public void Configure(EntityTypeBuilder<PayFrom> e)
    {
        e.ToTable("PayFrom", "dbo");
        e.HasKey(x => x.PayFromName);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PayFromName).ValueGeneratedNever();
        e.Property(x => x.PayFromName).HasColumnType("VarChar(50)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
    }
}
