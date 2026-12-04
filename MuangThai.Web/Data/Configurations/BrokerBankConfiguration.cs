using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class BrokerBankConfiguration : IEntityTypeConfiguration<BrokerBank>
{
    public void Configure(EntityTypeBuilder<BrokerBank> e)
    {
        e.ToTable("BrokerBank", "dbo");
        e.HasKey(x => x.BrokBankID);
        e.Property(x => x.BrokBankID).ValueGeneratedOnAdd();
        e.Property(x => x.BrokBankID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.AccountNo).HasColumnType("VarChar(50)");
        e.Property(x => x.AccountName).HasColumnType("VarChar(250)");
        e.Property(x => x.BankName).HasColumnType("VarChar(50)");
        e.Property(x => x.BankBranch).HasColumnType("VarChar(50)");
        e.Property(x => x.LogoPath).HasColumnType("VarChar(250)");
        e.HasOne(x => x.Broker).WithMany(x => x.BrokerBanks).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
