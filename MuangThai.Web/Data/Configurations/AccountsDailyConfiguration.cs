using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountsDailyConfiguration : IEntityTypeConfiguration<AccountsDaily>
{
    public void Configure(EntityTypeBuilder<AccountsDaily> e)
    {
        e.ToTable("AccountsDaily", "dbo");
        e.HasKey(x => x.DocID);
        e.Property(x => x.DocID).ValueGeneratedNever();
        e.Property(x => x.DocID).HasColumnType("Int");
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.DocDate).HasColumnType("DateTime");
        e.Property(x => x.JournalCode).HasColumnType("VarChar(20)");
        e.Property(x => x.Description).HasColumnType("VarChar(250)");
        e.Property(x => x.DepartCode).HasColumnType("VarChar(20)");
        e.Property(x => x.ProjectCode).HasColumnType("VarChar(20)");
        e.Property(x => x.DebitAmount).HasColumnType("Money");
        e.Property(x => x.CreditAmount).HasColumnType("Money");
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.FDocID).HasColumnType("Int");
        e.Property(x => x.RefDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserAddCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserAddDate).HasColumnType("DateTime");
        e.Property(x => x.UserEditCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserEditDate).HasColumnType("DateTime");
    }
}
