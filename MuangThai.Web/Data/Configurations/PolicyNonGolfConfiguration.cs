using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonGolfConfiguration : IEntityTypeConfiguration<PolicyNonGolf>
{
    public void Configure(EntityTypeBuilder<PolicyNonGolf> e)
    {
        e.ToTable("PolicyNonGolf", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.PlanName).HasColumnType("VarChar(50)");
        e.Property(x => x.HoleGroup).HasColumnType("Money");
        e.Property(x => x.HoleOther).HasColumnType("Money");
        e.Property(x => x.GolfPiece).HasColumnType("Money");
        e.Property(x => x.GolfAccident).HasColumnType("Money");
        e.Property(x => x.Third).HasColumnType("Money");
        e.Property(x => x.Personal).HasColumnType("Money");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyNonGolf).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
