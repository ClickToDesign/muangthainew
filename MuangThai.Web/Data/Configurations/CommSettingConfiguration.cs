using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CommSettingConfiguration : IEntityTypeConfiguration<CommSetting>
{
    public void Configure(EntityTypeBuilder<CommSetting> e)
    {
        e.ToTable("CommSetting", "dbo");
        e.HasKey(x => x.CommID);
        e.Property(x => x.CommID).ValueGeneratedOnAdd();
        e.Property(x => x.CommID).HasColumnType("Int");
        e.Property(x => x.ReferID).HasColumnType("Int");
        e.Property(x => x.ReferType).HasColumnType("Char(1)");
        e.Property(x => x.InsureID).HasColumnType("Int");
        e.Property(x => x.PolTypeID).HasColumnType("Int");
        e.Property(x => x.CommType).HasColumnType("Char(1)");
        e.Property(x => x.CalDate).HasColumnType("Char(1)");
        e.HasOne(x => x.Insure).WithMany(x => x.CommSettings).HasForeignKey(x => x.InsureID).HasPrincipalKey(x => x.InsureID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.PolicyType).WithMany(x => x.CommSettings).HasForeignKey(x => x.PolTypeID).HasPrincipalKey(x => x.PolTypeID).OnDelete(DeleteBehavior.NoAction);
    }
}
