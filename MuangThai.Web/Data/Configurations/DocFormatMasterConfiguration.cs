using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DocFormatMasterConfiguration : IEntityTypeConfiguration<DocFormatMaster>
{
    public void Configure(EntityTypeBuilder<DocFormatMaster> e)
    {
        e.ToTable("DocFormatMasters", "dbo");
        e.HasKey(x => x.DocTable);
        e.Property(x => x.DocTable).ValueGeneratedNever();
        e.Property(x => x.DocTable).HasColumnType("VarChar(50)");
        e.Property(x => x.DocName).HasColumnType("VarChar(50)");
        e.Property(x => x.DocFormat).HasColumnType("VarChar(50)");
        e.Property(x => x.StartValue).HasColumnType("Int");
        e.Property(x => x.NumMonth).HasColumnType("VarChar(50)");
        e.Property(x => x.NumYear).HasColumnType("VarChar(50)");
        e.Property(x => x.YearType).HasColumnType("VarChar(50)");
        e.Property(x => x.FixAuto).HasColumnType("Bit");
    }
}
