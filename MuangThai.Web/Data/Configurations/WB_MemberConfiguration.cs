using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class WB_MemberConfiguration : IEntityTypeConfiguration<WB_Member>
{
    public void Configure(EntityTypeBuilder<WB_Member> e)
    {
        e.ToTable("WB_Member", "dbo");
        e.HasKey(x => x.MemEmail);
        e.Property(x => x.MemEmail).ValueGeneratedNever();
        e.Property(x => x.MemEmail).HasColumnType("VarChar(250)");
        e.Property(x => x.MemPassw).HasColumnType("VarChar(50)");
        e.Property(x => x.MemName).HasColumnType("VarChar(250)");
    }
}
