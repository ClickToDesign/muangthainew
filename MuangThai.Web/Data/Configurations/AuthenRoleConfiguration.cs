using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AuthenRoleConfiguration : IEntityTypeConfiguration<AuthenRole>
{
    public void Configure(EntityTypeBuilder<AuthenRole> e)
    {
        e.ToTable("AuthenRole", "dbo");
        e.HasKey(x => x.RoleID);
        e.Property(x => x.RoleID).ValueGeneratedOnAdd();
        e.Property(x => x.RoleID).HasColumnType("Int");
        e.Property(x => x.RoleName).HasColumnType("VarChar(50)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.Active).HasColumnType("Bit");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.AuthenRoles).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
