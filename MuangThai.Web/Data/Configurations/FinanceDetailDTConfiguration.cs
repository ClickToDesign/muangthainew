using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class FinanceDetailDTConfiguration : IEntityTypeConfiguration<FinanceDetailDT>
{
    public void Configure(EntityTypeBuilder<FinanceDetailDT> e)
    {
        e.ToTable("FinanceDetailDT", "dbo");
        e.HasNoKey();
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.DocNo).HasColumnType("VarChar(30)");
        e.Property(x => x.TranDate).HasColumnType("DateTime");
        e.Property(x => x.RefNo).HasColumnType("VarChar(30)");
        e.Property(x => x.Description).HasColumnType("Text");
        e.Property(x => x.Count).HasColumnType("VarChar(5)");
        e.Property(x => x.Amount).HasColumnType("Money");
        e.Property(x => x.Vat).HasColumnType("Money");
        e.Property(x => x.VatBaht).HasColumnType("Money");
        e.Property(x => x.Tax).HasColumnType("Money");
        e.Property(x => x.TaxBaht).HasColumnType("Money");
        e.Property(x => x.NetAmount).HasColumnType("Money");
        e.Property(x => x.OldAmount).HasColumnType("Money");
        e.Property(x => x.NewAmount).HasColumnType("Money");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.Status).HasColumnType("Char(1)");
    }
}
