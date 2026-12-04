using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PayTypeConfiguration : IEntityTypeConfiguration<PayType>
{
    public void Configure(EntityTypeBuilder<PayType> e)
    {
        e.ToTable("PayType", "dbo");
        e.HasKey(x => x.Name);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.Name).ValueGeneratedNever();
        e.Property(x => x.Name).HasColumnType("VarChar(50)");
    }
}
