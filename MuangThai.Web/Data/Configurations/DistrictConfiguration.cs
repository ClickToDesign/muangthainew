using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> e)
    {
        e.ToTable("District", "dbo");
        e.HasKey(x => x.DistID);
        e.Property(x => x.DistID).ValueGeneratedOnAdd();
        e.Property(x => x.DistID).HasColumnType("Int");
        e.Property(x => x.DistName).HasColumnType("VarChar(50)");
        e.Property(x => x.ProvID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.Districts).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Broker1).WithMany(x => x.Districts1).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
