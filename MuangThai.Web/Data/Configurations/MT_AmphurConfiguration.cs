using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class MT_AmphurConfiguration : IEntityTypeConfiguration<MT_Amphur>
{
    public void Configure(EntityTypeBuilder<MT_Amphur> e)
    {
        e.ToTable("MT_Amphur", "dbo");
        e.HasKey(x => x.AmpID);
        e.Property(x => x.AmpID).ValueGeneratedOnAdd();
        e.Property(x => x.AmpID).HasColumnType("Int");
        e.Property(x => x.AmpNameTH).HasColumnType("NVarChar(150)");
        e.Property(x => x.AmpNameEN).HasColumnType("NVarChar(150)");
        e.Property(x => x.ProvID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
    }
}
