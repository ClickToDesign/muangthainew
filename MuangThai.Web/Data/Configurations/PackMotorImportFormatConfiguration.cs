using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PackMotorImportFormatConfiguration : IEntityTypeConfiguration<PackMotorImportFormat>
{
    public void Configure(EntityTypeBuilder<PackMotorImportFormat> e)
    {
        e.ToTable("PackMotorImportFormat", "dbo");
        e.HasKey(x => new { x.BrokerCode, x.ColumnCode });
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.BrokerCode).ValueGeneratedNever();
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.ColumnCode).ValueGeneratedNever();
        e.Property(x => x.ColumnCode).HasColumnType("VarChar(50)");
    }
}
