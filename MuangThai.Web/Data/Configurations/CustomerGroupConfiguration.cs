using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CustomerGroupConfiguration : IEntityTypeConfiguration<CustomerGroup>
{
    public void Configure(EntityTypeBuilder<CustomerGroup> e)
    {
        e.ToTable("CustomerGroup", "dbo");
        e.HasKey(x => x.CustGroupID);
        e.Property(x => x.CustGroupID).ValueGeneratedOnAdd();
        e.Property(x => x.CustGroupID).HasColumnType("Int");
        e.Property(x => x.CustGroupCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CustGroupName).HasColumnType("VarChar(50)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.CustomerGroups).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.CustomerGroup1).WithMany(x => x.CustomerGroup2).HasForeignKey(x => x.CustGroupID).HasPrincipalKey(x => x.CustGroupID).OnDelete(DeleteBehavior.NoAction);
    }
}
