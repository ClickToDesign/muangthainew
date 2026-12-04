using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class WB_NewConfiguration : IEntityTypeConfiguration<WB_New>
{
    public void Configure(EntityTypeBuilder<WB_New> e)
    {
        e.ToTable("WB_News", "dbo");
        e.HasKey(x => x.NewsID);
        e.Property(x => x.NewsID).ValueGeneratedOnAdd();
        e.Property(x => x.NewsID).HasColumnType("Int");
        e.Property(x => x.NewsHeader).HasColumnType("NVarChar(250)");
        e.Property(x => x.NewsDetail).HasColumnType("Text");
        e.Property(x => x.NewsPic).HasColumnType("NVarChar(250)");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
    }
}
