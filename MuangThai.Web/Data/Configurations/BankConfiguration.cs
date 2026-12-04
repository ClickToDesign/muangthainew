using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class BankConfiguration : IEntityTypeConfiguration<Bank>
{
    public void Configure(EntityTypeBuilder<Bank> e)
    {
        e.ToTable("Bank", "dbo");
        e.HasKey(x => x.BankID);
        e.Property(x => x.BankID).ValueGeneratedOnAdd();
        e.Property(x => x.BankID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.BankAlias).HasColumnType("VarChar(50)");
        e.Property(x => x.BankName).HasColumnType("VarChar(150)");
        e.HasOne(x => x.Broker).WithMany(x => x.Banks).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
