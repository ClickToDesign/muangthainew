using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class TaxInvoiceHDConfiguration : IEntityTypeConfiguration<TaxInvoiceHD>
{
    public void Configure(EntityTypeBuilder<TaxInvoiceHD> e)
    {
        e.ToTable("TaxInvoiceHD", "dbo");
        e.HasKey(x => x.HTaxInvCode);
        e.Property(x => x.HTaxInvCode).ValueGeneratedNever();
        e.Property(x => x.HTaxInvCode).HasColumnType("VarChar(5)");
        e.Property(x => x.HTaxInvName).HasColumnType("VarChar(50)");
    }
}
