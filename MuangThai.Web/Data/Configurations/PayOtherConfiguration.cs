using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PayOtherConfiguration : IEntityTypeConfiguration<PayOther>
{
    public void Configure(EntityTypeBuilder<PayOther> e)
    {
        e.ToTable("PayOther", "dbo");
        e.HasKey(x => x.OtherCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.OtherCode).ValueGeneratedNever();
        e.Property(x => x.OtherCode).HasColumnType("VarChar(10)");
        e.Property(x => x.OtherName).HasColumnType("VarChar(50)");
    }
}
