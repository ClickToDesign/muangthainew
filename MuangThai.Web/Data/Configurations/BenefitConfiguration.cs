using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class BenefitConfiguration : IEntityTypeConfiguration<Benefit>
{
    public void Configure(EntityTypeBuilder<Benefit> e)
    {
        e.ToTable("Benefit", "dbo");
        e.HasKey(x => x.ClientNo);
        e.Property(x => x.ClientNo).ValueGeneratedNever();
        e.Property(x => x.ClientNo).HasColumnType("VarChar(10)");
        e.Property(x => x.BenefitName).HasColumnType("VarChar(250)");
    }
}
