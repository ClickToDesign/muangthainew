using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonTAConfiguration : IEntityTypeConfiguration<PolicyNonTA>
{
    public void Configure(EntityTypeBuilder<PolicyNonTA> e)
    {
        e.ToTable("PolicyNonTA", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.PlanName).HasColumnType("VarChar(50)");
        e.Property(x => x.LossOfLifeSum).HasColumnType("Money");
        e.Property(x => x.MedicalSum).HasColumnType("Money");
        e.Property(x => x.TripCancelSum).HasColumnType("Money");
        e.Property(x => x.CurtailSum).HasColumnType("Money");
        e.Property(x => x.HijeckingSum).HasColumnType("Money");
        e.Property(x => x.TravelDelaySum).HasColumnType("Money");
        e.Property(x => x.LossDemageSum).HasColumnType("Money");
        e.Property(x => x.BaggageDelaySum).HasColumnType("Money");
        e.Property(x => x.PersLegalSum).HasColumnType("Money");
        e.Property(x => x.LossOfPassSum).HasColumnType("Money");
        e.Property(x => x.OtherSum).HasColumnType("Money");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyNonTA).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
