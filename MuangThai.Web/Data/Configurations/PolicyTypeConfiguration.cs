using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyTypeConfiguration : IEntityTypeConfiguration<PolicyType>
{
    public void Configure(EntityTypeBuilder<PolicyType> e)
    {
        e.ToTable("PolicyType", "dbo");
        e.HasKey(x => x.PolTypeID);
        e.Property(x => x.PolTypeID).ValueGeneratedOnAdd();
        e.Property(x => x.PolTypeID).HasColumnType("Int");
        e.Property(x => x.PolTypeDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.PolTypeAlias).HasColumnType("VarChar(50)");
        e.Property(x => x.PolTypeName).HasColumnType("VarChar(100)");
        e.Property(x => x.PolGroupID).HasColumnType("VarChar(1)");
        e.Property(x => x.PolTypeCode).HasColumnType("VarChar(5)");
        e.Property(x => x.PolTypeGroupID).HasColumnType("Int");
        e.Property(x => x.PolTypeGroupSub).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.PolicyTypes).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
