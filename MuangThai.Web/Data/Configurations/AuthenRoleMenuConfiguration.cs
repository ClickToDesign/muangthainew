using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AuthenRoleMenuConfiguration : IEntityTypeConfiguration<AuthenRoleMenu>
{
    public void Configure(EntityTypeBuilder<AuthenRoleMenu> e)
    {
        e.ToTable("AuthenRoleMenu", "dbo");
        e.HasKey(x => new { x.RoleID, x.MenuID });
        e.Property(x => x.RoleID).ValueGeneratedNever();
        e.Property(x => x.RoleID).HasColumnType("Int");
        e.Property(x => x.MenuID).ValueGeneratedNever();
        e.Property(x => x.MenuID).HasColumnType("Int");
        e.Property(x => x.IsView).HasColumnType("Bit");
        e.Property(x => x.IsAdd).HasColumnType("Bit");
        e.Property(x => x.IsEdit).HasColumnType("Bit");
        e.Property(x => x.IsDelete).HasColumnType("Bit");
        e.HasOne(x => x.AuthenMenu).WithMany(x => x.AuthenRoleMenus).HasForeignKey(x => x.MenuID).HasPrincipalKey(x => x.MenuID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.AuthenRole).WithMany(x => x.AuthenRoleMenus).HasForeignKey(x => x.RoleID).HasPrincipalKey(x => x.RoleID).OnDelete(DeleteBehavior.NoAction);
    }
}
