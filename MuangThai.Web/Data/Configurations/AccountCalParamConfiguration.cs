using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountCalParamConfiguration : IEntityTypeConfiguration<AccountCalParam>
{
    public void Configure(EntityTypeBuilder<AccountCalParam> e)
    {
        e.ToTable("AccountCalParam", "dbo");
        e.HasKey(x => x.ParameterCode);
        e.Property(x => x.ParameterCode).ValueGeneratedNever();
        e.Property(x => x.ParameterCode).HasColumnType("VarChar(50)");
        e.Property(x => x.ParameterName).HasColumnType("VarChar(100)");
    }
}
