using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class ClauseGroupConfiguration : IEntityTypeConfiguration<ClauseGroup>
{
    public void Configure(EntityTypeBuilder<ClauseGroup> e)
    {
        e.ToTable("ClauseGroup", "dbo");
        e.HasKey(x => x.GroupCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.GroupCode).ValueGeneratedNever();
        e.Property(x => x.GroupCode).HasColumnType("VarChar(10)");
        e.Property(x => x.GroupName).HasColumnType("VarChar(200)");
    }
}
