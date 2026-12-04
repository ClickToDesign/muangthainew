using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class FileResourceConfiguration : IEntityTypeConfiguration<FileResource>
{
    public void Configure(EntityTypeBuilder<FileResource> e)
    {
        e.ToTable("FileResource", "dbo");
        e.HasKey(x => x.FileID);
        e.Property(x => x.FileID).ValueGeneratedOnAdd();
        e.Property(x => x.FileID).HasColumnType("Int");
        e.Property(x => x.FilePath).HasColumnType("VarChar(250)");
        e.Property(x => x.Description).HasColumnType("VarChar(250)");
        e.Property(x => x.RefID).HasColumnType("Int");
        e.Property(x => x.RefTable).HasColumnType("VarChar(20)");
        e.Property(x => x.RefName).HasColumnType("VarChar(30)");
    }
}
