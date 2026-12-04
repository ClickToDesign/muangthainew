using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CommDetailConfiguration : IEntityTypeConfiguration<CommDetail>
{
    public void Configure(EntityTypeBuilder<CommDetail> e)
    {
        e.ToTable("CommDetail", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.CommID).HasColumnType("Int");
        e.Property(x => x.CountDay).HasColumnType("Int");
        e.Property(x => x.CommReceiveType).HasColumnType("Char(1)");
        e.Property(x => x.CommReceiveAmount).HasColumnType("Money");
        e.Property(x => x.CommExcessType).HasColumnType("Char(1)");
        e.Property(x => x.CommExcessAmount).HasColumnType("Money");
        e.Property(x => x.CommIssueType).HasColumnType("Char(1)");
        e.Property(x => x.CommIssueAmount).HasColumnType("Money");
        e.Property(x => x.CommOnlineType).HasColumnType("Char(1)");
        e.Property(x => x.CommOnlineAmount).HasColumnType("Money");
        e.HasOne(x => x.CommSetting).WithMany(x => x.CommDetails).HasForeignKey(x => x.CommID).HasPrincipalKey(x => x.CommID).OnDelete(DeleteBehavior.NoAction);
    }
}
