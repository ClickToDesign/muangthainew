using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class FinanceOtherConfiguration : IEntityTypeConfiguration<FinanceOther>
{
    public void Configure(EntityTypeBuilder<FinanceOther> e)
    {
        e.ToTable("FinanceOther", "dbo");
        e.HasKey(x => x.DocNo);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.DocNo).ValueGeneratedNever();
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.DocType).HasColumnType("Char(1)");
        e.Property(x => x.PaymentDate).HasColumnType("DateTime");
        e.Property(x => x.AppointDate).HasColumnType("DateTime");
        e.Property(x => x.Journal).HasColumnType("VarChar(20)");
        e.Property(x => x.Prefix).HasColumnType("VarChar(10)");
        e.Property(x => x.Name).HasColumnType("VarChar(100)");
        e.Property(x => x.Address).HasColumnType("VarChar(70)");
        e.Property(x => x.Tambon).HasColumnType("VarChar(50)");
        e.Property(x => x.Amphur).HasColumnType("VarChar(50)");
        e.Property(x => x.Provin).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.PayDetail).HasColumnType("VarChar(250)");
        e.Property(x => x.PayType).HasColumnType("VarChar(50)");
        e.Property(x => x.ProductsCount).HasColumnType("Int");
        e.Property(x => x.UnitPrice).HasColumnType("Money");
        e.Property(x => x.PriceBeforeTax).HasColumnType("Money");
        e.Property(x => x.TotalPrice).HasColumnType("Money");
        e.Property(x => x.VATPerc).HasColumnType("Money");
        e.Property(x => x.VATBaht).HasColumnType("Money");
        e.Property(x => x.DiscPerc).HasColumnType("Money");
        e.Property(x => x.DiscBaht).HasColumnType("Money");
        e.Property(x => x.TaxPerc).HasColumnType("Money");
        e.Property(x => x.TaxBaht).HasColumnType("Money");
        e.Property(x => x.NetPrice).HasColumnType("Money");
        e.Property(x => x.Remark).HasColumnType("VarChar(250)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserAddCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserAddDate).HasColumnType("DateTime");
        e.Property(x => x.UserEditCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserEditDate).HasColumnType("DateTime");
    }
}
