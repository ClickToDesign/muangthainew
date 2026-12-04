using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountsChartConfiguration : IEntityTypeConfiguration<AccountsChart>
{
    public void Configure(EntityTypeBuilder<AccountsChart> e)
    {
        e.ToTable("AccountsChart", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.AccountCode).HasColumnType("VarChar(20)");
        e.Property(x => x.AccountName1).HasColumnType("VarChar(100)");
        e.Property(x => x.AccountName2).HasColumnType("VarChar(100)");
        e.Property(x => x.AccountParent).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
    }
}
