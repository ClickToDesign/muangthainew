using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class QuotationDetailMTIConfiguration : IEntityTypeConfiguration<QuotationDetailMTI>
{
    public void Configure(EntityTypeBuilder<QuotationDetailMTI> e)
    {
        e.ToTable("QuotationDetailMTI", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.QuotID).HasColumnType("Int");
        e.Property(x => x.ClassId).HasColumnType("Int");
        e.Property(x => x.ClassNo).HasColumnType("Int");
        e.Property(x => x.ClassName).HasColumnType("VarChar(250)");
        e.Property(x => x.CampaignCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CampaignTitle).HasColumnType("VarChar(250)");
        e.Property(x => x.CampaignDescription).HasColumnType("VarChar(250)");
        e.Property(x => x.PackageCode).HasColumnType("VarChar(20)");
        e.Property(x => x.VehicleCode).HasColumnType("VarChar(20)");
        e.Property(x => x.VehicleKey).HasColumnType("VarChar(20)");
        e.Property(x => x.PackageDescription).HasColumnType("VarChar(250)");
        e.Property(x => x.WorkShop).HasColumnType("VarChar(10)");
        e.Property(x => x.CanAssignDriver).HasColumnType("Bit");
        e.Property(x => x.TPBI_PerPerson).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TPBI_PerTime).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TPPD).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Excess).HasColumnType("Decimal(18,2)");
        e.Property(x => x.FTSI).HasColumnType("Decimal(18,2)");
        e.Property(x => x.ODSI_PerTime).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Deduct_Schuldig).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Seat).HasColumnType("Int");
        e.Property(x => x.DriverCount).HasColumnType("Int");
        e.Property(x => x.RohYoh1).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PassengerCount).HasColumnType("Int");
        e.Property(x => x.RohYoh1_PerPerson).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RohYoh2_PerPerson).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RohYoh3_PerTime).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RohYoh1Premium).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RohYoh2Premium).HasColumnType("Decimal(18,2)");
        e.Property(x => x.RohYoh3Premium).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Burglary).HasColumnType("Decimal(18,2)");
        e.Property(x => x.NameChangePremium).HasColumnType("Decimal(18,2)");
        e.Property(x => x.UnNameChangePremium).HasColumnType("Decimal(18,2)");
        e.Property(x => x.SumBasePremAndAllRohYoh).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Deduct).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Fleet).HasColumnType("Decimal(18,2)");
        e.Property(x => x.NCBType).HasColumnType("VarChar(10)");
        e.Property(x => x.NCBLoad).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OtherDisc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TotalLoadDisc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PrevRateCalc).HasColumnType("VarChar(10)");
        e.Property(x => x.Gross).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Stamp).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Vat).HasColumnType("Decimal(18,2)");
        e.Property(x => x.NetPremium).HasColumnType("Decimal(18,2)");
        e.Property(x => x.CoverageDetail).HasColumnType("VarChar(250)");
        e.HasOne(x => x.QuotationHeadMTI).WithMany(x => x.QuotationDetailMTIs).HasForeignKey(x => x.QuotID).HasPrincipalKey(x => x.QuotID).OnDelete(DeleteBehavior.NoAction);
    }
}
