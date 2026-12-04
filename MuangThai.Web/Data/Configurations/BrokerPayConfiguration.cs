using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class BrokerPayConfiguration : IEntityTypeConfiguration<BrokerPay>
{
    public void Configure(EntityTypeBuilder<BrokerPay> e)
    {
        e.ToTable("BrokerPay", "dbo");
        e.HasKey(x => x.BrokerPayID);
        e.Property(x => x.BrokerPayID).ValueGeneratedOnAdd();
        e.Property(x => x.BrokerPayID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.BrokerPayCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CentID).HasColumnType("Int");
        e.Property(x => x.Prefix).HasColumnType("VarChar(150)");
        e.Property(x => x.Alias).HasColumnType("VarChar(20)");
        e.Property(x => x.Name).HasColumnType("VarChar(250)");
        e.Property(x => x.Address).HasColumnType("VarChar(250)");
        e.Property(x => x.SubDistrict).HasColumnType("VarChar(50)");
        e.Property(x => x.District).HasColumnType("VarChar(50)");
        e.Property(x => x.Province).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.Phone).HasColumnType("VarChar(50)");
        e.Property(x => x.Fax).HasColumnType("VarChar(30)");
        e.Property(x => x.BillPrefix).HasColumnType("VarChar(150)");
        e.Property(x => x.BillName).HasColumnType("VarChar(250)");
        e.Property(x => x.BillAddress).HasColumnType("VarChar(250)");
        e.Property(x => x.BillSubDistrict).HasColumnType("VarChar(50)");
        e.Property(x => x.BillDistrict).HasColumnType("VarChar(50)");
        e.Property(x => x.BillProvince).HasColumnType("VarChar(50)");
        e.Property(x => x.BillZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.BillPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.BillFax).HasColumnType("VarChar(30)");
        e.Property(x => x.Email).HasColumnType("VarChar(250)");
        e.Property(x => x.PersType).HasColumnType("Char(1)");
        e.Property(x => x.IDCard).HasColumnType("VarChar(20)");
        e.Property(x => x.TaxNo).HasColumnType("VarChar(30)");
        e.Property(x => x.LogoPath).HasColumnType("VarChar(250)");
        e.Property(x => x.Status).HasColumnType("Bit");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.BrokerPays).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
