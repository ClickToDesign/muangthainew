using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonFireLocalConfiguration : IEntityTypeConfiguration<PolicyNonFireLocal>
{
    public void Configure(EntityTypeBuilder<PolicyNonFireLocal> e)
    {
        e.ToTable("PolicyNonFireLocal", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.FireAddress).HasColumnType("VarChar(100)");
        e.Property(x => x.FireTumbol).HasColumnType("VarChar(50)");
        e.Property(x => x.FireAmphoe).HasColumnType("VarChar(50)");
        e.Property(x => x.FireProvince).HasColumnType("VarChar(50)");
        e.Property(x => x.FirePostCode).HasColumnType("VarChar(5)");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyNonFireLocals).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
