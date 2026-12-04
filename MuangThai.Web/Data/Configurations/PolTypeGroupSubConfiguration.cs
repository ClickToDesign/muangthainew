using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolTypeGroupSubConfiguration : IEntityTypeConfiguration<PolTypeGroupSub>
{
    public void Configure(EntityTypeBuilder<PolTypeGroupSub> e)
    {
        e.ToTable("PolTypeGroupSub", "dbo");
        e.HasKey(x => x.GroupSubID);
        e.Property(x => x.GroupSubID).ValueGeneratedOnAdd();
        e.Property(x => x.GroupSubID).HasColumnType("Int");
        e.Property(x => x.GroupSubCode).HasColumnType("VarChar(20)");
        e.Property(x => x.GroupSubName).HasColumnType("VarChar(50)");
        e.Property(x => x.GroupID).HasColumnType("Int");
        e.Property(x => x.SumInsureStatus).HasColumnType("Bit");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.PolTypeGroup).WithMany(x => x.PolTypeGroupSubs).HasForeignKey(x => x.GroupID).HasPrincipalKey(x => x.GroupID).OnDelete(DeleteBehavior.NoAction);
    }
}
