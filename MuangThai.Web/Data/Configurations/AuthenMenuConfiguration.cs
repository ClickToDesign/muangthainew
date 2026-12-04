using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AuthenMenuConfiguration : IEntityTypeConfiguration<AuthenMenu>
{
    public void Configure(EntityTypeBuilder<AuthenMenu> e)
    {
        e.ToTable("AuthenMenu", "dbo");
        e.HasKey(x => x.MenuID);
        e.Property(x => x.MenuID).ValueGeneratedOnAdd();
        e.Property(x => x.MenuID).HasColumnType("Int");
        e.Property(x => x.MenuCode).HasColumnType("NVarChar(10)");
        e.Property(x => x.MenuName).HasColumnType("NVarChar(100)");
        e.Property(x => x.MenuLink).HasColumnType("NVarChar(250)");
        e.Property(x => x.MenuIcon).HasColumnType("NVarChar(50)");
        e.Property(x => x.ParentID).HasColumnType("Int");
        e.Property(x => x.OrderNo).HasColumnType("Int");
        e.Property(x => x.Active).HasColumnType("Bit");
        e.Property(x => x.IsView).HasColumnType("Bit");
        e.Property(x => x.IsAdd).HasColumnType("Bit");
        e.Property(x => x.IsEdit).HasColumnType("Bit");
        e.Property(x => x.IsDelete).HasColumnType("Bit");
        e.Property(x => x.MenuType).HasColumnType("NChar(1)");
    }
}
