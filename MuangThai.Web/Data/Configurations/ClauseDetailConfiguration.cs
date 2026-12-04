using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class ClauseDetailConfiguration : IEntityTypeConfiguration<ClauseDetail>
{
    public void Configure(EntityTypeBuilder<ClauseDetail> e)
    {
        e.ToTable("ClauseDetail", "dbo");
        e.HasKey(x => x.ClauseCode);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.ClauseCode).ValueGeneratedNever();
        e.Property(x => x.ClauseCode).HasColumnType("VarChar(10)");
        e.Property(x => x.ClauseName).HasColumnType("VarChar(225)");
        e.Property(x => x.GroupCode).HasColumnType("VarChar(10)");
        e.HasOne(x => x.ClauseGroup).WithMany(x => x.ClauseDetails).HasForeignKey(x => x.GroupCode).HasPrincipalKey(x => x.GroupCode).OnDelete(DeleteBehavior.NoAction);
    }
}
