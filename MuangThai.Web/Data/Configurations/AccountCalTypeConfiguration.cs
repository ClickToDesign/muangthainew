using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountCalTypeConfiguration : IEntityTypeConfiguration<AccountCalType>
{
    public void Configure(EntityTypeBuilder<AccountCalType> e)
    {
        e.ToTable("AccountCalType", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.AccountCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CalculateType).HasColumnType("Char(1)");
        e.Property(x => x.CalculateAction).HasColumnType("VarChar(250)");
        e.Property(x => x.DocNoType).HasColumnType("VarChar(1)");
        e.Property(x => x.AccountType).HasColumnType("VarChar(5)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
    }
}
