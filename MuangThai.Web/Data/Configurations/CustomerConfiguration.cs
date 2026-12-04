using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> e)
    {
        e.ToTable("Customer", "dbo");
        e.HasKey(x => x.CustID);
        e.Property(x => x.CustID).ValueGeneratedOnAdd();
        e.Property(x => x.CustID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.AgentID).HasColumnType("Int");
        e.Property(x => x.CustCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CentID).HasColumnType("Int");
        e.Property(x => x.Alias).HasColumnType("VarChar(20)");
        e.Property(x => x.Prefix).HasColumnType("VarChar(150)");
        e.Property(x => x.Name).HasColumnType("VarChar(250)");
        e.Property(x => x.Mobile).HasColumnType("VarChar(15)");
        e.Property(x => x.Fax).HasColumnType("VarChar(30)");
        e.Property(x => x.Phone).HasColumnType("VarChar(30)");
        e.Property(x => x.Email).HasColumnType("VarChar(250)");
        e.Property(x => x.IDCard).HasColumnType("VarChar(20)");
        e.Property(x => x.TaxNo).HasColumnType("VarChar(30)");
        e.Property(x => x.PersType).HasColumnType("Char(1)");
        e.Property(x => x.CustGroupID).HasColumnType("Int");
        e.Property(x => x.Remark).HasColumnType("VarChar(250)");
        e.Property(x => x.LogoPath).HasColumnType("VarChar(250)");
        e.Property(x => x.BillAddress).HasColumnType("VarChar(250)");
        e.Property(x => x.BillSubDist).HasColumnType("VarChar(50)");
        e.Property(x => x.BillDistrict).HasColumnType("VarChar(50)");
        e.Property(x => x.BillProvince).HasColumnType("VarChar(50)");
        e.Property(x => x.BillZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.BillMobile).HasColumnType("VarChar(50)");
        e.Property(x => x.BillFax).HasColumnType("VarChar(50)");
        e.Property(x => x.BillPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.ContactName).HasColumnType("VarChar(250)");
        e.Property(x => x.ContactMobile).HasColumnType("VarChar(15)");
        e.Property(x => x.ContactPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.ContactFax).HasColumnType("VarChar(30)");
        e.Property(x => x.ContactEmail).HasColumnType("VarChar(250)");
        e.Property(x => x.ContactRemark).HasColumnType("VarChar(250)");
        e.Property(x => x.ReceiveName).HasColumnType("VarChar(250)");
        e.Property(x => x.ReceiveMobile).HasColumnType("VarChar(15)");
        e.Property(x => x.ReceivePhone).HasColumnType("VarChar(50)");
        e.Property(x => x.ReceiveFax).HasColumnType("VarChar(30)");
        e.Property(x => x.ReceiveEmail).HasColumnType("VarChar(250)");
        e.Property(x => x.ReceiveRemark).HasColumnType("VarChar(250)");
        e.Property(x => x.AccountName).HasColumnType("VarChar(100)");
        e.Property(x => x.AccountMobile).HasColumnType("VarChar(15)");
        e.Property(x => x.AccountPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.AccountFax).HasColumnType("VarChar(30)");
        e.Property(x => x.AccountEmail).HasColumnType("VarChar(250)");
        e.Property(x => x.AccountRemark).HasColumnType("VarChar(250)");
        e.Property(x => x.Status).HasColumnType("Bit");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.Customers).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
