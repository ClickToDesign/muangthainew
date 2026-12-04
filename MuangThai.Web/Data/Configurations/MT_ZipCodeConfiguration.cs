using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class MT_ZipCodeConfiguration : IEntityTypeConfiguration<MT_ZipCode>
{
    public void Configure(EntityTypeBuilder<MT_ZipCode> e)
    {
        e.ToTable("MT_ZipCode", "dbo");
        e.HasKey(x => x.ZipID);
        e.Property(x => x.ZipID).ValueGeneratedOnAdd();
        e.Property(x => x.ZipID).HasColumnType("Int");
        e.Property(x => x.DistID).HasColumnType("Int");
        e.Property(x => x.ZipCode).HasColumnType("NVarChar(5)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
    }
}
