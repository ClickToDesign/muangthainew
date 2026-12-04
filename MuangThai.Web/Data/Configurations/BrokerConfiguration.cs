using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class BrokerConfiguration : IEntityTypeConfiguration<Broker>
{
    public void Configure(EntityTypeBuilder<Broker> e)
    {
        e.ToTable("Broker", "dbo");
        e.HasKey(x => x.BrokerID);
        e.Property(x => x.BrokerID).ValueGeneratedOnAdd();
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CentID).HasColumnType("Int");
        e.Property(x => x.Prefix).HasColumnType("VarChar(150)");
        e.Property(x => x.Alias).HasColumnType("VarChar(20)");
        e.Property(x => x.Name).HasColumnType("VarChar(250)");
        e.Property(x => x.Address).HasColumnType("VarChar(250)");
        e.Property(x => x.SubDistrict).HasColumnType("VarChar(50)");
        e.Property(x => x.District).HasColumnType("VarChar(50)");
        e.Property(x => x.Province).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.PrefixEN).HasColumnType("VarChar(150)");
        e.Property(x => x.NameEN).HasColumnType("VarChar(250)");
        e.Property(x => x.AddressEN).HasColumnType("VarChar(250)");
        e.Property(x => x.SubDistrictEN).HasColumnType("VarChar(50)");
        e.Property(x => x.DistrictEN).HasColumnType("VarChar(50)");
        e.Property(x => x.ProvinceEN).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCodeEN).HasColumnType("VarChar(5)");
        e.Property(x => x.Phone).HasColumnType("VarChar(50)");
        e.Property(x => x.Fax).HasColumnType("VarChar(30)");
        e.Property(x => x.Email).HasColumnType("VarChar(250)");
        e.Property(x => x.PersType).HasColumnType("Char(1)");
        e.Property(x => x.IDCard).HasColumnType("VarChar(20)");
        e.Property(x => x.TaxNo).HasColumnType("VarChar(30)");
        e.Property(x => x.OwnerName).HasColumnType("VarChar(250)");
        e.Property(x => x.LicenseNo).HasColumnType("VarChar(50)");
        e.Property(x => x.PayPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.PayFax).HasColumnType("VarChar(30)");
        e.Property(x => x.PayEmail).HasColumnType("VarChar(250)");
        e.Property(x => x.LineID).HasColumnType("VarChar(30)");
        e.Property(x => x.UserCount).HasColumnType("Int");
        e.Property(x => x.UserStock).HasColumnType("Int");
        e.Property(x => x.FinaDocFormat).HasColumnType("Bit");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.LogoPath).HasColumnType("VarChar(250)");
        e.Property(x => x.Status).HasColumnType("Bit");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
    }
}
