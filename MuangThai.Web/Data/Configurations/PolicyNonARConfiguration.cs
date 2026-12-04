using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonARConfiguration : IEntityTypeConfiguration<PolicyNonAR>
{
    public void Configure(EntityTypeBuilder<PolicyNonAR> e)
    {
        e.ToTable("PolicyNonAR", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.ArAddress).HasColumnType("VarChar(100)");
        e.Property(x => x.ArTumbol).HasColumnType("VarChar(50)");
        e.Property(x => x.ArAmphoe).HasColumnType("VarChar(50)");
        e.Property(x => x.ArProvince).HasColumnType("VarChar(50)");
        e.Property(x => x.ArPostCode).HasColumnType("VarChar(5)");
    }
}
