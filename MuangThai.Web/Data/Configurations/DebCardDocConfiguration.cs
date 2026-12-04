using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DebCardDocConfiguration : IEntityTypeConfiguration<DebCardDoc>
{
    public void Configure(EntityTypeBuilder<DebCardDoc> e)
    {
        e.ToTable("DebCardDoc", "dbo");
        e.HasKey(x => x.DebDocID);
        e.Property(x => x.DebDocID).ValueGeneratedOnAdd();
        e.Property(x => x.DebDocID).HasColumnType("Int");
        e.Property(x => x.DebCardID).HasColumnType("Int");
        e.Property(x => x.SendDate).HasColumnType("DateTime");
        e.Property(x => x.DocDetail).HasColumnType("VarChar(250)");
        e.Property(x => x.SendName).HasColumnType("VarChar(70)");
        e.Property(x => x.RecName).HasColumnType("VarChar(70)");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.Refdoc).HasColumnType("VarChar(20)");
    }
}
