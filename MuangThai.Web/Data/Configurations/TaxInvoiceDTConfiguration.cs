using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class TaxInvoiceDTConfiguration : IEntityTypeConfiguration<TaxInvoiceDT>
{
    public void Configure(EntityTypeBuilder<TaxInvoiceDT> e)
    {
        e.ToTable("TaxInvoiceDT", "dbo");
        e.HasKey(x => new { x.HTaxInvCode, x.DTaxInvCode });
        e.Property(x => x.HTaxInvCode).ValueGeneratedNever();
        e.Property(x => x.HTaxInvCode).HasColumnType("VarChar(5)");
        e.Property(x => x.DTaxInvCode).ValueGeneratedNever();
        e.Property(x => x.DTaxInvCode).HasColumnType("VarChar(5)");
        e.Property(x => x.DTaxInvName).HasColumnType("VarChar(50)");
        e.HasOne(x => x.TaxInvoiceHD).WithMany(x => x.TaxInvoiceDTs).HasForeignKey(x => x.HTaxInvCode).HasPrincipalKey(x => x.HTaxInvCode).OnDelete(DeleteBehavior.NoAction);
    }
}
