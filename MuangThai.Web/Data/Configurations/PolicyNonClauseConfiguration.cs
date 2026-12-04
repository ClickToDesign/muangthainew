using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonClauseConfiguration : IEntityTypeConfiguration<PolicyNonClause>
{
    public void Configure(EntityTypeBuilder<PolicyNonClause> e)
    {
        e.ToTable("PolicyNonClause", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.ClauseName).HasColumnType("VarChar(225)");
    }
}
