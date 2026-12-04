using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PacketMotorConfiguration : IEntityTypeConfiguration<PacketMotor>
{
    public void Configure(EntityTypeBuilder<PacketMotor> e)
    {
        e.ToTable("PacketMotor", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PackCode).HasColumnType("VarChar(20)");
        e.Property(x => x.BodilyDrivCount).HasColumnType("Int");
        e.Property(x => x.BodilyDrivCover).HasColumnType("Money");
        e.Property(x => x.BodilyPassCount).HasColumnType("Int");
        e.Property(x => x.BodilyPassCover).HasColumnType("Money");
        e.Property(x => x.TempDrivPers).HasColumnType("Int");
        e.Property(x => x.TempDrivBaht).HasColumnType("Money");
        e.Property(x => x.TempPassPers).HasColumnType("Int");
        e.Property(x => x.TempPassBaht).HasColumnType("Money");
        e.Property(x => x.MedicalPers).HasColumnType("Int");
        e.Property(x => x.MedicalBaht).HasColumnType("Money");
        e.Property(x => x.MedicalPassPers).HasColumnType("Int");
        e.Property(x => x.MedicalPassBaht).HasColumnType("Money");
        e.Property(x => x.BailBondIns).HasColumnType("Money");
        e.Property(x => x.RenovType).HasColumnType("VarChar(1)");
        e.Property(x => x.SumInsure).HasColumnType("Money");
        e.Property(x => x.OwnDamage).HasColumnType("Money");
        e.Property(x => x.OwnAmtDeduc).HasColumnType("Money");
        e.Property(x => x.FireTheft).HasColumnType("Money");
        e.Property(x => x.ThirdBodilyPers).HasColumnType("Money");
        e.Property(x => x.ThirdBodilyAccid).HasColumnType("Money");
        e.Property(x => x.ThirdCtpl).HasColumnType("Money");
        e.Property(x => x.ThirdAmtDeduc).HasColumnType("Money");
        e.Property(x => x.AgeDiscBaht).HasColumnType("Money");
        e.Property(x => x.CarBrand).HasColumnType("VarChar(50)");
        e.Property(x => x.CarModel).HasColumnType("VarChar(50)");
        e.Property(x => x.DriverAge).HasColumnType("VarChar(50)");
        e.Property(x => x.DriverSpecify).HasColumnType("Char(1)");
        e.Property(x => x.FleetDiscBaht).HasColumnType("Money");
        e.Property(x => x.Fuel).HasColumnType("VarChar(50)");
        e.Property(x => x.ModelYearCount).HasColumnType("VarChar(4)");
        e.Property(x => x.ModelYearEn).HasColumnType("VarChar(4)");
        e.Property(x => x.ModelYearTh).HasColumnType("VarChar(4)");
        e.Property(x => x.NCBDiscBaht).HasColumnType("Money");
        e.Property(x => x.NumCC).HasColumnType("Int");
        e.Property(x => x.NumGvw).HasColumnType("Int");
        e.Property(x => x.NumSea).HasColumnType("Int");
        e.Property(x => x.OtherDiscBaht).HasColumnType("Money");
        e.Property(x => x.PMMotCode).HasColumnType("VarChar(5)");
        e.Property(x => x.Rate).HasColumnType("VarChar(1)");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.SumInsureMax).HasColumnType("Money");
        e.Property(x => x.SumInsureMin).HasColumnType("Money");
        e.Property(x => x.SurchAmtBaht).HasColumnType("Money");
        e.Property(x => x.Flood).HasColumnType("Money");
    }
}
