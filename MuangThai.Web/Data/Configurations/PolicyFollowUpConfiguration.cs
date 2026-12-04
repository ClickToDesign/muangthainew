using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyFollowUpConfiguration : IEntityTypeConfiguration<PolicyFollowUp>
{
    public void Configure(EntityTypeBuilder<PolicyFollowUp> e)
    {
        e.ToTable("PolicyFollowUp", "dbo");
        e.HasKey(x => x.FollowID);
        e.Property(x => x.FollowID).ValueGeneratedOnAdd();
        e.Property(x => x.FollowID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.FollowDate).HasColumnType("Date");
        e.Property(x => x.FollowName).HasColumnType("VarChar(150)");
        e.Property(x => x.FollowDetail).HasColumnType("VarChar(250)");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyFollowUps).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
