using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountsDailyDetailConfiguration : IEntityTypeConfiguration<AccountsDailyDetail>
{
    public void Configure(EntityTypeBuilder<AccountsDailyDetail> e)
    {
        e.ToTable("AccountsDailyDetail", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.DocID).HasColumnType("Int");
        e.Property(x => x.AccountCode).HasColumnType("VarChar(20)");
        e.Property(x => x.Description).HasColumnType("VarChar(250)");
        e.Property(x => x.Debit).HasColumnType("Money");
        e.Property(x => x.Credit).HasColumnType("Money");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.RefDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.PolCode).HasColumnType("VarChar(30)");
        e.Property(x => x.PolTypeGroup).HasColumnType("Char(1)");
        e.HasOne(x => x.AccountsDaily).WithMany(x => x.AccountsDailyDetails).HasForeignKey(x => x.DocID).HasPrincipalKey(x => x.DocID).OnDelete(DeleteBehavior.NoAction);
    }
}
