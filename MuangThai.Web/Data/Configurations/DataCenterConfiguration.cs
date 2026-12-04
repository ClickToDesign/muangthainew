using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DataCenterConfiguration : IEntityTypeConfiguration<DataCenter>
{
    public void Configure(EntityTypeBuilder<DataCenter> e)
    {
        e.ToTable("DataCenter", "dbo");
        e.HasKey(x => x.CentID);
        e.Property(x => x.CentID).ValueGeneratedOnAdd();
        e.Property(x => x.CentID).HasColumnType("Int");
        e.Property(x => x.CentName).HasColumnType("VarChar(250)");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
    }
}
