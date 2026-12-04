using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonAccidentConfiguration : IEntityTypeConfiguration<PolicyNonAccident>
{
    public void Configure(EntityTypeBuilder<PolicyNonAccident> e)
    {
        e.ToTable("PolicyNonAccident", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.LossOfLife1).HasColumnType("Money");
        e.Property(x => x.LossOfLife2).HasColumnType("Money");
        e.Property(x => x.TotalDisMax).HasColumnType("Money");
        e.Property(x => x.TotalDisSum).HasColumnType("Money");
        e.Property(x => x.PartialDisMax).HasColumnType("Money");
        e.Property(x => x.PartialDisSum).HasColumnType("Money");
        e.Property(x => x.MedicalSum).HasColumnType("Money");
        e.Property(x => x.DrivingSum).HasColumnType("Money");
        e.Property(x => x.TravelingSum).HasColumnType("Money");
        e.Property(x => x.PlayingSum).HasColumnType("Money");
        e.Property(x => x.StrikeSum).HasColumnType("Money");
        e.Property(x => x.WarSum).HasColumnType("Money");
    }
}
