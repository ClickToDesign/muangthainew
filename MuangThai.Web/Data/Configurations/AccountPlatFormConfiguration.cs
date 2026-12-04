using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountPlatFormConfiguration : IEntityTypeConfiguration<AccountPlatForm>
{
    public void Configure(EntityTypeBuilder<AccountPlatForm> e)
    {
        e.ToTable("AccountPlatForm", "dbo");
        e.HasNoKey();
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.Code).HasColumnType("VarChar(20)");
        e.Property(x => x.Name).HasColumnType("VarChar(100)");
        e.Property(x => x.CodeGL).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
    }
}
