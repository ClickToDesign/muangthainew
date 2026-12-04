using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolTypeGroupConfiguration : IEntityTypeConfiguration<PolTypeGroup>
{
    public void Configure(EntityTypeBuilder<PolTypeGroup> e)
    {
        e.ToTable("PolTypeGroup", "dbo");
        e.HasKey(x => x.GroupID);
        e.Property(x => x.GroupID).ValueGeneratedOnAdd();
        e.Property(x => x.GroupID).HasColumnType("Int");
        e.Property(x => x.GroupCode).HasColumnType("VarChar(20)");
        e.Property(x => x.GroupName).HasColumnType("VarChar(50)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.PolTypeGroups).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
