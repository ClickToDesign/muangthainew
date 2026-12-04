using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class JournalConfiguration : IEntityTypeConfiguration<Journal>
{
    public void Configure(EntityTypeBuilder<Journal> e)
    {
        e.ToTable("Journal", "dbo");
        e.HasKey(x => x.JournalID);
        e.Property(x => x.JournalID).ValueGeneratedOnAdd();
        e.Property(x => x.JournalID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.JournalCode).HasColumnType("VarChar(20)");
        e.Property(x => x.JournalNameTH).HasColumnType("VarChar(50)");
        e.Property(x => x.JournalNameEN).HasColumnType("VarChar(50)");
        e.Property(x => x.FinanceMenu).HasColumnType("VarChar(2)");
    }
}
