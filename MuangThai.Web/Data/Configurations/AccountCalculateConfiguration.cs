using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountCalculateConfiguration : IEntityTypeConfiguration<AccountCalculate>
{
    public void Configure(EntityTypeBuilder<AccountCalculate> e)
    {
        e.ToTable("AccountCalculate", "dbo");
        e.HasKey(x => x.BrokerCode);
        e.Property(x => x.BrokerCode).ValueGeneratedNever();
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.RECDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.PAYDocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.RECJournalCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PAYJournalCode).HasColumnType("VarChar(20)");
        e.Property(x => x.RECDepartCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PAYDepartCode).HasColumnType("VarChar(20)");
        e.Property(x => x.RECProjectCode).HasColumnType("VarChar(20)");
        e.Property(x => x.PAYProjectCode).HasColumnType("VarChar(20)");
        e.Property(x => x.RECAccountMotor).HasColumnType("VarChar(20)");
        e.Property(x => x.PAYAccountMotor).HasColumnType("VarChar(20)");
    }
}
