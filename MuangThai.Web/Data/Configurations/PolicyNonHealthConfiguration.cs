using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonHealthConfiguration : IEntityTypeConfiguration<PolicyNonHealth>
{
    public void Configure(EntityTypeBuilder<PolicyNonHealth> e)
    {
        e.ToTable("PolicyNonHealth", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.PlanName).HasColumnType("VarChar(50)");
        e.Property(x => x.DailyRoom).HasColumnType("Money");
        e.Property(x => x.GeneralExp).HasColumnType("Money");
        e.Property(x => x.SurgicalFee).HasColumnType("Money");
        e.Property(x => x.DoctorVisit).HasColumnType("Money");
        e.Property(x => x.ConsultFee).HasColumnType("Money");
        e.Property(x => x.DueAccident).HasColumnType("Money");
        e.Property(x => x.DueSickness).HasColumnType("Money");
        e.Property(x => x.DentalCare).HasColumnType("Money");
        e.Property(x => x.Additional1).HasColumnType("Money");
        e.Property(x => x.Additional2).HasColumnType("Money");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyNonHealth).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
