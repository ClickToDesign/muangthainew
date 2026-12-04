using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyImportFollowUpConfiguration : IEntityTypeConfiguration<PolicyImportFollowUp>
{
    public void Configure(EntityTypeBuilder<PolicyImportFollowUp> e)
    {
        e.ToTable("PolicyImportFollowUp", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.FollowDate).HasColumnType("DateTime");
        e.Property(x => x.FollowName).HasColumnType("VarChar(70)");
        e.Property(x => x.FollowDetail).HasColumnType("VarChar(250)");
        e.HasOne(x => x.PolicyImport).WithMany(x => x.PolicyImportFollowUps).HasForeignKey(x => x.PolDocNo).HasPrincipalKey(x => x.PolDocNo).OnDelete(DeleteBehavior.NoAction);
    }
}
