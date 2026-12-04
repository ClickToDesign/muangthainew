using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class FeesTypeConfiguration : IEntityTypeConfiguration<FeesType>
{
    public void Configure(EntityTypeBuilder<FeesType> e)
    {
        e.ToTable("FeesType", "dbo");
        e.HasKey(x => x.FeesCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.FeesCode).ValueGeneratedNever();
        e.Property(x => x.FeesCode).HasColumnType("VarChar(10)");
        e.Property(x => x.FeesName).HasColumnType("VarChar(30)");
    }
}
