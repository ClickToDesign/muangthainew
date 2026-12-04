using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PayDetailConfiguration : IEntityTypeConfiguration<PayDetail>
{
    public void Configure(EntityTypeBuilder<PayDetail> e)
    {
        e.ToTable("PayDetail", "dbo");
        e.HasKey(x => new { x.DocCode, x.BrokerID });
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.DocCode).ValueGeneratedNever();
        e.Property(x => x.DocCode).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerID).ValueGeneratedNever();
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.DocPay).HasColumnType("Char(1)");
        e.Property(x => x.DocType).HasColumnType("Char(1)");
        e.Property(x => x.DocStatus).HasColumnType("Char(1)");
        e.Property(x => x.DocDate).HasColumnType("DateTime");
        e.Property(x => x.BookNo).HasColumnType("VarChar(20)");
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.PayNo).HasColumnType("VarChar(30)");
        e.Property(x => x.PayNoType).HasColumnType("VarChar(10)");
        e.Property(x => x.PayNoCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PayFrom).HasColumnType("VarChar(50)");
        e.Property(x => x.PayDate).HasColumnType("DateTime");
        e.Property(x => x.BankName).HasColumnType("VarChar(50)");
        e.Property(x => x.BankBranch).HasColumnType("VarChar(50)");
        e.Property(x => x.PayName).HasColumnType("VarChar(250)");
        e.Property(x => x.PayAddress).HasColumnType("VarChar(250)");
        e.Property(x => x.PayTaxNo).HasColumnType("VarChar(20)");
        e.Property(x => x.PayIDCard).HasColumnType("VarChar(20)");
        e.Property(x => x.PayStatus).HasColumnType("Char(1)");
        e.Property(x => x.PayName1).HasColumnType("VarChar(250)");
        e.Property(x => x.PayAddress1).HasColumnType("VarChar(250)");
        e.Property(x => x.PayTaxNo1).HasColumnType("VarChar(20)");
        e.Property(x => x.PayIDCard1).HasColumnType("VarChar(20)");
        e.Property(x => x.PayPerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PayAmount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Amount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Fees).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Lack).HasColumnType("Decimal(18,2)");
        e.Property(x => x.Excess).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TotalCross).HasColumnType("Decimal(18,2)");
        e.Property(x => x.PayToType).HasColumnType("Char(1)");
        e.Property(x => x.PayToName).HasColumnType("VarChar(70)");
        e.Property(x => x.DocCite).HasColumnType("VarChar(20)");
        e.Property(x => x.DocCiteFrom).HasColumnType("VarChar(20)");
        e.Property(x => x.PayFromName).HasColumnType("VarChar(70)");
        e.Property(x => x.NameMoney).HasColumnType("VarChar(30)");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.CodePayName1).HasColumnType("VarChar(30)");
        e.Property(x => x.PersTypePayName1).HasColumnType("Char(1)");
        e.Property(x => x.StatusPayName1).HasColumnType("Char(1)");
        e.Property(x => x.IncomeTaxType).HasColumnType("VarChar(5)");
        e.Property(x => x.HTaxInvCode).HasColumnType("VarChar(5)");
        e.Property(x => x.HTaxInvDesc).HasColumnType("VarChar(50)");
        e.Property(x => x.DTaxInvCode).HasColumnType("VarChar(5)");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.PayDetails).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
