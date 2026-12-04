using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyMotorConfiguration : IEntityTypeConfiguration<PolicyMotor>
{
    public void Configure(EntityTypeBuilder<PolicyMotor> e)
    {
        e.ToTable("PolicyMotor", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.PolCarType).HasColumnType("Char(1)");
        e.Property(x => x.DeductDiscPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DeductDiscBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.FleetDiscPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.FleetDiscBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.AgeDiscPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.AgeDiscBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.NCBDiscPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.NCBDiscBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OtherDiscPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OtherDiscBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.SurchAmtPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.SurchAmtBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BodilyDrivCount).HasColumnType("Int");
        e.Property(x => x.BodilyDrivCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BodilyPassCount).HasColumnType("Int");
        e.Property(x => x.BodilyPassCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TempDrivPers).HasColumnType("Int");
        e.Property(x => x.TempDrivBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TempPassPers).HasColumnType("Int");
        e.Property(x => x.TempPassBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MedicalPers).HasColumnType("Int");
        e.Property(x => x.MedicalBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MedicalPassPers).HasColumnType("Int");
        e.Property(x => x.MedicalPassBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BailBondIns).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RenovType).HasColumnType("Char(1)");
        e.Property(x => x.SumInsure).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OwnDamage).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OwnAmtDeduc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.FireTheft).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdBodilyPers).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdBodilyAccid).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdCtpl).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdAmtDeduc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Flood).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Terrorism).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Accessories).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Beneficiary).HasColumnType("VarChar(250)");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyMotor).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
