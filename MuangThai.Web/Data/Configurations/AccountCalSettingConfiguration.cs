using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class AccountCalSettingConfiguration : IEntityTypeConfiguration<AccountCalSetting>
{
    public void Configure(EntityTypeBuilder<AccountCalSetting> e)
    {
        e.ToTable("AccountCalSetting", "dbo");
        e.HasKey(x => x.RowID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.CalculateCode).HasColumnType("VarChar(20)");
        e.Property(x => x.CalculateSetting).HasColumnType("VarChar(250)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
    }
}
