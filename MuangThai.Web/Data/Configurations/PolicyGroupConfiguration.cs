using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyGroupConfiguration : IEntityTypeConfiguration<PolicyGroup>
{
    public void Configure(EntityTypeBuilder<PolicyGroup> e)
    {
        e.ToTable("PolicyGroup", "dbo");
        e.HasKey(x => x.GroupCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.GroupCode).ValueGeneratedNever();
        e.Property(x => x.GroupCode).HasColumnType("VarChar(10)");
        e.Property(x => x.GroupName).HasColumnType("VarChar(50)");
    }
}
