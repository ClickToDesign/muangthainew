using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class InsureConfiguration : IEntityTypeConfiguration<Insure>
{
    public void Configure(EntityTypeBuilder<Insure> e)
    {
        e.ToTable("Insure", "dbo");
        e.HasKey(x => x.InsureID);
        e.Property(x => x.InsureID).ValueGeneratedOnAdd();
        e.Property(x => x.InsureID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.InsureCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CentID).HasColumnType("Int");
        e.Property(x => x.Prefix).HasColumnType("VarChar(150)");
        e.Property(x => x.Alias).HasColumnType("VarChar(20)");
        e.Property(x => x.Name).HasColumnType("VarChar(100)");
        e.Property(x => x.Address).HasColumnType("VarChar(150)");
        e.Property(x => x.SubDistrict).HasColumnType("VarChar(50)");
        e.Property(x => x.District).HasColumnType("VarChar(50)");
        e.Property(x => x.Province).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.PrefixEN).HasColumnType("VarChar(150)");
        e.Property(x => x.NameEN).HasColumnType("VarChar(100)");
        e.Property(x => x.AddressEN).HasColumnType("VarChar(150)");
        e.Property(x => x.SubDistrictEN).HasColumnType("VarChar(50)");
        e.Property(x => x.DistrictEN).HasColumnType("VarChar(50)");
        e.Property(x => x.ProvinceEN).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCodeEN).HasColumnType("VarChar(5)");
        e.Property(x => x.Phone).HasColumnType("VarChar(50)");
        e.Property(x => x.Fax).HasColumnType("VarChar(30)");
        e.Property(x => x.Website).HasColumnType("VarChar(100)");
        e.Property(x => x.Email).HasColumnType("VarChar(50)");
        e.Property(x => x.PersType).HasColumnType("Char(1)");
        e.Property(x => x.IDCard).HasColumnType("VarChar(20)");
        e.Property(x => x.TaxNo).HasColumnType("VarChar(30)");
        e.Property(x => x.AccidentPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.TypePremCP).HasColumnType("Char(1)");
        e.Property(x => x.FireDocFormat).HasColumnType("VarChar(20)");
        e.Property(x => x.FireDocMonth).HasColumnType("Char(2)");
        e.Property(x => x.FireDocYear).HasColumnType("Char(2)");
        e.Property(x => x.FireDocNum).HasColumnType("Int");
        e.Property(x => x.MarineDocFormat).HasColumnType("VarChar(20)");
        e.Property(x => x.MarineDocMonth).HasColumnType("Char(2)");
        e.Property(x => x.MarineDocYear).HasColumnType("Char(2)");
        e.Property(x => x.MarineDocNum).HasColumnType("Int");
        e.Property(x => x.MotorDocFormat).HasColumnType("VarChar(20)");
        e.Property(x => x.MotorDocMonth).HasColumnType("Char(2)");
        e.Property(x => x.MotorDocYear).HasColumnType("Char(2)");
        e.Property(x => x.MotorDocNum).HasColumnType("Int");
        e.Property(x => x.MiscDocFormat).HasColumnType("VarChar(20)");
        e.Property(x => x.MiscDocMonth).HasColumnType("Char(2)");
        e.Property(x => x.MiscDocYear).HasColumnType("Char(2)");
        e.Property(x => x.MiscDocNum).HasColumnType("Int");
        e.Property(x => x.PolPicture).HasColumnType("VarChar(100)");
        e.Property(x => x.PolCalStart).HasColumnType("SmallInt");
        e.Property(x => x.PolCalEnd).HasColumnType("SmallInt");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.LogoPath).HasColumnType("VarChar(250)");
        e.Property(x => x.Status).HasColumnType("Bit");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.Insures).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
