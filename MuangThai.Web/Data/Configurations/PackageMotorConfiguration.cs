using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PackageMotorConfiguration : IEntityTypeConfiguration<PackageMotor>
{
    public void Configure(EntityTypeBuilder<PackageMotor> e)
    {
        e.ToTable("PackageMotor", "dbo");
        e.HasKey(x => x.PackageID);
        e.Property(x => x.PackageID).ValueGeneratedNever();
        e.Property(x => x.PackageID).HasColumnType("Int");
        e.Property(x => x.MotorMtID).HasColumnType("Int");
        e.Property(x => x.StartYear).HasColumnType("Int");
        e.Property(x => x.EndYear).HasColumnType("Int");
        e.Property(x => x.CCMin).HasColumnType("VarChar(10)");
        e.Property(x => x.CCMax).HasColumnType("VarChar(10)");
        e.Property(x => x.BodilyDrivCount).HasColumnType("SmallInt");
        e.Property(x => x.BodilyDrivCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BodilyPassCount).HasColumnType("SmallInt");
        e.Property(x => x.BodilyPassCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TempDrivPers).HasColumnType("SmallInt");
        e.Property(x => x.TempDrivCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TempPassPers).HasColumnType("SmallInt");
        e.Property(x => x.TempPassCover).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MedicalPers).HasColumnType("SmallInt");
        e.Property(x => x.MedicalBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.MedicalPassPers).HasColumnType("SmallInt");
        e.Property(x => x.MedicalPassBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BailBondIns).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RenovType).HasColumnType("NChar(1)");
        e.Property(x => x.OwnDamage).HasColumnType("NVarChar(250)");
        e.Property(x => x.OwnAmtDeduc).HasColumnType("NVarChar(250)");
        e.Property(x => x.FireTheft).HasColumnType("NVarChar(250)");
        e.Property(x => x.Flood).HasColumnType("NVarChar(250)");
        e.Property(x => x.Terrorism).HasColumnType("NVarChar(250)");
        e.Property(x => x.Accessories).HasColumnType("NVarChar(250)");
        e.Property(x => x.ThirdBodilyPers).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdBodilyAccid).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdCtpl).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ThirdAmtDeduc).HasColumnType("Decimal(18,2)");
        e.HasOne(x => x.CarCodeMT).WithMany(x => x.PackageMotors).HasForeignKey(x => x.MotorMtID).HasPrincipalKey(x => x.MotorMtID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.PackagePolType).WithMany(x => x.PackageMotor).HasForeignKey(x => x.PackageID).HasPrincipalKey(x => x.PackageID).OnDelete(DeleteBehavior.NoAction);
    }
}
