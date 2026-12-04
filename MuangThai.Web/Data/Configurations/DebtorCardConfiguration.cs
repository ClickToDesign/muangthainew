using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DebtorCardConfiguration : IEntityTypeConfiguration<DebtorCard>
{
    public void Configure(EntityTypeBuilder<DebtorCard> e)
    {
        e.ToTable("DebtorCard", "dbo");
        e.HasKey(x => x.DebCardID);
        e.Property(x => x.DebCardID).ValueGeneratedOnAdd();
        e.Property(x => x.DebCardID).HasColumnType("Int");
        e.Property(x => x.DebCardNo).HasColumnType("VarChar(20)");
        e.Property(x => x.QuotPolID).HasColumnType("Int");
        e.Property(x => x.QuotDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.TranDate).HasColumnType("DateTime");
        e.Property(x => x.InsureID).HasColumnType("Int");
        e.Property(x => x.AgentID).HasColumnType("Int");
        e.Property(x => x.Prefix).HasColumnType("VarChar(30)");
        e.Property(x => x.DebCode).HasColumnType("VarChar(20)");
        e.Property(x => x.DebName).HasColumnType("VarChar(100)");
        e.Property(x => x.Address).HasColumnType("VarChar(70)");
        e.Property(x => x.SubDistrict).HasColumnType("VarChar(50)");
        e.Property(x => x.District).HasColumnType("VarChar(50)");
        e.Property(x => x.Province).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.Phone).HasColumnType("VarChar(50)");
        e.Property(x => x.Mobile).HasColumnType("VarChar(15)");
        e.Property(x => x.Licno).HasColumnType("VarChar(30)");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.DebStatus).HasColumnType("Char(1)");
        e.Property(x => x.RecType).HasColumnType("Char(1)");
        e.Property(x => x.FeePerc).HasColumnType("Decimal(18,2)");
        e.Property(x => x.FeeBaht).HasColumnType("Decimal(18,2)");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
    }
}
