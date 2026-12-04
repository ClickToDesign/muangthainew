using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonFireConfiguration : IEntityTypeConfiguration<PolicyNonFire>
{
    public void Configure(EntityTypeBuilder<PolicyNonFire> e)
    {
        e.ToTable("PolicyNonFire", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.PossessType).HasColumnType("Char(1)");
        e.Property(x => x.PremRate).HasColumnType("Money");
        e.Property(x => x.PremSurcharge).HasColumnType("Money");
        e.Property(x => x.PremAmount).HasColumnType("Money");
        e.Property(x => x.FEDiscRate).HasColumnType("Money");
        e.Property(x => x.AddPremRate).HasColumnType("Money");
        e.Property(x => x.AddPremAmount).HasColumnType("Money");
        e.Property(x => x.NoOfStoreys).HasColumnType("VarChar(10)");
        e.Property(x => x.ExternalWall).HasColumnType("VarChar(30)");
        e.Property(x => x.UpperFloor).HasColumnType("VarChar(30)");
        e.Property(x => x.RoofBeam).HasColumnType("VarChar(30)");
        e.Property(x => x.Roof).HasColumnType("VarChar(30)");
        e.Property(x => x.NoOfBuild).HasColumnType("VarChar(10)");
        e.Property(x => x.TotalInterArea).HasColumnType("VarChar(30)");
        e.Property(x => x.WallCode).HasColumnType("VarChar(10)");
        e.Property(x => x.PoleCode).HasColumnType("VarChar(10)");
        e.Property(x => x.BeamCode).HasColumnType("VarChar(10)");
        e.Property(x => x.FloorCode).HasColumnType("VarChar(10)");
        e.Property(x => x.Occupancy).HasColumnType("VarChar(100)");
        e.Property(x => x.RiskExpCode).HasColumnType("VarChar(10)");
        e.Property(x => x.RiskExtCode).HasColumnType("VarChar(10)");
        e.Property(x => x.ClassOfConst).HasColumnType("VarChar(10)");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyNonFire).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
