using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyOrderConfiguration : IEntityTypeConfiguration<PolicyOrder>
{
    public void Configure(EntityTypeBuilder<PolicyOrder> e)
    {
        e.ToTable("PolicyOrder", "dbo");
        e.HasKey(x => x.PolOrderID);
        e.Property(x => x.PolOrderID).ValueGeneratedOnAdd();
        e.Property(x => x.PolOrderID).HasColumnType("Int");
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.NotifNo).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.InsureID).HasColumnType("Int");
        e.Property(x => x.AgentID).HasColumnType("Int");
        e.Property(x => x.PolTypeID).HasColumnType("Int");
        e.Property(x => x.CustID).HasColumnType("Int");
        e.Property(x => x.Prefix).HasColumnType("VarChar(150)");
        e.Property(x => x.CustName).HasColumnType("VarChar(250)");
        e.Property(x => x.Address).HasColumnType("VarChar(250)");
        e.Property(x => x.HouseNo).HasColumnType("VarChar(50)");
        e.Property(x => x.Building).HasColumnType("VarChar(50)");
        e.Property(x => x.VillageNo).HasColumnType("VarChar(50)");
        e.Property(x => x.VillageName).HasColumnType("VarChar(50)");
        e.Property(x => x.Lane).HasColumnType("VarChar(50)");
        e.Property(x => x.Road).HasColumnType("VarChar(50)");
        e.Property(x => x.SubDistrict).HasColumnType("VarChar(50)");
        e.Property(x => x.District).HasColumnType("VarChar(50)");
        e.Property(x => x.Province).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.IDCard).HasColumnType("VarChar(13)");
        e.Property(x => x.TaxNo).HasColumnType("VarChar(30)");
        e.Property(x => x.Phone).HasColumnType("VarChar(50)");
        e.Property(x => x.Fax).HasColumnType("VarChar(50)");
        e.Property(x => x.Email).HasColumnType("VarChar(250)");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.SumInsureMin).HasColumnType("Decimal(18,2)");
        e.Property(x => x.SumInsureMax).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OrderPrice).HasColumnType("Decimal(18,2)");
        e.Property(x => x.OrderStatusCode).HasColumnType("Char(1)");
        e.Property(x => x.Discount).HasColumnType("Decimal(18,2)");
        e.Property(x => x.DiscType).HasColumnType("Char(1)");
        e.Property(x => x.DiscDetail).HasColumnType("VarChar(250)");
        e.Property(x => x.Giveaway).HasColumnType("VarChar(250)");
        e.Property(x => x.Year).HasColumnType("Int");
        e.Property(x => x.ViewBy).HasColumnType("Int");
        e.Property(x => x.ViewDate).HasColumnType("DateTime");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.PolicyOrders).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Insure).WithMany(x => x.PolicyOrders).HasForeignKey(x => x.InsureID).HasPrincipalKey(x => x.InsureID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.PolicyType).WithMany(x => x.PolicyOrders).HasForeignKey(x => x.PolTypeID).HasPrincipalKey(x => x.PolTypeID).OnDelete(DeleteBehavior.NoAction);
    }
}
