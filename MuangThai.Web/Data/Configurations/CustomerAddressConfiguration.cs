using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> e)
    {
        e.ToTable("CustomerAddress", "dbo");
        e.HasKey(x => x.CustAddrID);
        e.Property(x => x.CustAddrID).ValueGeneratedOnAdd();
        e.Property(x => x.CustAddrID).HasColumnType("Int");
        e.Property(x => x.CustID).HasColumnType("Int");
        e.Property(x => x.HouseNo).HasColumnType("VarChar(50)");
        e.Property(x => x.Building).HasColumnType("VarChar(50)");
        e.Property(x => x.VillageNo).HasColumnType("VarChar(50)");
        e.Property(x => x.VillageName).HasColumnType("VarChar(50)");
        e.Property(x => x.Lane).HasColumnType("VarChar(50)");
        e.Property(x => x.Road).HasColumnType("VarChar(50)");
        e.Property(x => x.SubDist).HasColumnType("VarChar(50)");
        e.Property(x => x.District).HasColumnType("VarChar(50)");
        e.Property(x => x.Province).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(50)");
        e.HasOne(x => x.Customer).WithMany(x => x.CustomerAddresses).HasForeignKey(x => x.CustID).HasPrincipalKey(x => x.CustID).OnDelete(DeleteBehavior.NoAction);
    }
}
