using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class PolicyNonCARConfiguration : IEntityTypeConfiguration<PolicyNonCAR>
{
    public void Configure(EntityTypeBuilder<PolicyNonCAR> e)
    {
        e.ToTable("PolicyNonCAR", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.OWNCompany).HasColumnType("VarChar(150)");
        e.Property(x => x.OWNContact).HasColumnType("VarChar(100)");
        e.Property(x => x.OWNMobile).HasColumnType("VarChar(15)");
        e.Property(x => x.OWNPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.OWNFax).HasColumnType("VarChar(30)");
        e.Property(x => x.OWNEmail).HasColumnType("VarChar(100)");
        e.Property(x => x.CTRCompany).HasColumnType("VarChar(150)");
        e.Property(x => x.CTRContact).HasColumnType("VarChar(100)");
        e.Property(x => x.CTRMobile).HasColumnType("VarChar(15)");
        e.Property(x => x.CTRPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.CTRFax).HasColumnType("VarChar(30)");
        e.Property(x => x.CTREmail).HasColumnType("VarChar(100)");
        e.Property(x => x.EGNCompany).HasColumnType("VarChar(150)");
        e.Property(x => x.EGNContact).HasColumnType("VarChar(100)");
        e.Property(x => x.EGNMobile).HasColumnType("VarChar(15)");
        e.Property(x => x.EGNPhone).HasColumnType("VarChar(50)");
        e.Property(x => x.EGNFax).HasColumnType("VarChar(30)");
        e.Property(x => x.EGNEmail).HasColumnType("VarChar(100)");
    }
}
