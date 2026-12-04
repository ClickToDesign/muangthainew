using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AgentGroupConfiguration : IEntityTypeConfiguration<AgentGroup>
{
    public void Configure(EntityTypeBuilder<AgentGroup> e)
    {
        e.ToTable("AgentGroup", "dbo");
        e.HasKey(x => x.AgentGroupID);
        e.Property(x => x.AgentGroupID).ValueGeneratedOnAdd();
        e.Property(x => x.AgentGroupID).HasColumnType("Int");
        e.Property(x => x.AgentGroupCode).HasColumnType("VarChar(20)");
        e.Property(x => x.AgentGroupName).HasColumnType("VarChar(50)");
        e.Property(x => x.RCCodeBranch).HasColumnType("VarChar(10)");
        e.Property(x => x.AgentRefCode).HasColumnType("VarChar(20)");
        e.Property(x => x.Region).HasColumnType("VarChar(5)");
        e.Property(x => x.Zone).HasColumnType("VarChar(5)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.AgentGroups).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
