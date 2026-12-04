using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountCalGroupConfiguration : IEntityTypeConfiguration<AccountCalGroup>
{
    public void Configure(EntityTypeBuilder<AccountCalGroup> e)
    {
        e.ToTable("AccountCalGroup", "dbo");
        e.HasNoKey();
        e.Property(x => x.CalculateGroupCode).HasColumnType("VarChar(10)");
        e.Property(x => x.CalculateGroupName).HasColumnType("VarChar(50)");
    }
}
