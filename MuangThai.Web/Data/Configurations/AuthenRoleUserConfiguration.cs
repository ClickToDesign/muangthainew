using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AuthenRoleUserConfiguration : IEntityTypeConfiguration<AuthenRoleUser>
{
    public void Configure(EntityTypeBuilder<AuthenRoleUser> e)
    {
        e.ToTable("AuthenRoleUser", "dbo");
        e.HasKey(x => new { x.RoleID, x.UserID });
        e.Property(x => x.RoleID).ValueGeneratedNever();
        e.Property(x => x.RoleID).HasColumnType("Int");
        e.Property(x => x.UserID).ValueGeneratedNever();
        e.Property(x => x.UserID).HasColumnType("Int");
        e.HasOne(x => x.AuthenRole).WithMany(x => x.AuthenRoleUsers).HasForeignKey(x => x.RoleID).HasPrincipalKey(x => x.RoleID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.AuthenUser).WithMany(x => x.AuthenRoleUsers).HasForeignKey(x => x.UserID).HasPrincipalKey(x => x.UserID).OnDelete(DeleteBehavior.NoAction);
    }
}
