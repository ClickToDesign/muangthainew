using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class QuotationHeadMTIConfiguration : IEntityTypeConfiguration<QuotationHeadMTI>
{
    public void Configure(EntityTypeBuilder<QuotationHeadMTI> e)
    {
        e.ToTable("QuotationHeadMTI", "dbo");
        e.HasKey(x => x.QuotID);
        e.Property(x => x.QuotID).ValueGeneratedOnAdd();
        e.Property(x => x.QuotID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.AgentID).HasColumnType("Int");
        e.Property(x => x.AgentNo).HasColumnType("VarChar(8)");
        e.Property(x => x.QuotationNo).HasColumnType("VarChar(20)");
        e.Property(x => x.QuotationDate).HasColumnType("Date");
        e.Property(x => x.CarBrand).HasColumnType("VarChar(50)");
        e.Property(x => x.CarBrandName).HasColumnType("VarChar(50)");
        e.Property(x => x.CarModel).HasColumnType("VarChar(50)");
        e.Property(x => x.CarModelName).HasColumnType("VarChar(50)");
        e.Property(x => x.CarYear).HasColumnType("VarChar(4)");
        e.Property(x => x.EngineSize).HasColumnType("VarChar(10)");
        e.Property(x => x.JobType).HasColumnType("Char(1)");
        e.Property(x => x.CarProv).HasColumnType("VarChar(10)");
        e.Property(x => x.FuelType).HasColumnType("VarChar(50)");
        e.Property(x => x.DoorSize).HasColumnType("VarChar(10)");
        e.Property(x => x.Transmission).HasColumnType("VarChar(50)");
    }
}
