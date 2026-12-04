using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AuthenUserConfiguration : IEntityTypeConfiguration<AuthenUser>
{
    public void Configure(EntityTypeBuilder<AuthenUser> e)
    {
        e.ToTable("AuthenUser", "dbo");
        e.HasKey(x => x.UserID);
        e.Property(x => x.UserID).ValueGeneratedOnAdd();
        e.Property(x => x.UserID).HasColumnType("Int");
        e.Property(x => x.UserName).HasColumnType("VarChar(250)");
        e.Property(x => x.Password).HasColumnType("VarChar(50)");
        e.Property(x => x.FullName).HasColumnType("VarChar(250)");
        e.Property(x => x.UserType).HasColumnType("Char(1)");
        e.Property(x => x.Gender).HasColumnType("Char(1)");
        e.Property(x => x.Mobile).HasColumnType("VarChar(20)");
        e.Property(x => x.Email).HasColumnType("VarChar(250)");
        e.Property(x => x.AgentID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.UserStatus).HasColumnType("Char(1)");
        e.Property(x => x.Active).HasColumnType("Bit");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
    }
}
