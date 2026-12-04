using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonMarConfiguration : IEntityTypeConfiguration<PolicyNonMar>
{
    public void Configure(EntityTypeBuilder<PolicyNonMar> e)
    {
        e.ToTable("PolicyNonMar", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.FirstProtect).HasColumnType("VarChar(150)");
        e.Property(x => x.LastProtect).HasColumnType("VarChar(150)");
        e.Property(x => x.Currency).HasColumnType("Char(3)");
        e.Property(x => x.InValue).HasColumnType("Money");
        e.Property(x => x.CurrExch).HasColumnType("Money");
        e.Property(x => x.RateExchange).HasColumnType("Money");
        e.Property(x => x.InsuredValue).HasColumnType("Money");
        e.Property(x => x.Rate).HasColumnType("Money");
        e.HasOne(x => x.Policy).WithMany(x => x.PolicyNonMar).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
