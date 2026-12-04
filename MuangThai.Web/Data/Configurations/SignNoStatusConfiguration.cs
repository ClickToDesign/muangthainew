using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class SignNoStatusConfiguration : IEntityTypeConfiguration<SignNoStatus>
{
    public void Configure(EntityTypeBuilder<SignNoStatus> e)
    {
        e.ToTable("SignNoStatus", "dbo");
        e.HasNoKey();
        e.Property(x => x.SignNo).HasColumnType("VarChar(13)");
        e.Property(x => x.PolicyNo).HasColumnType("VarChar(30)");
        e.Property(x => x.Status).HasColumnType("Char(2)");
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.TranDate).HasColumnType("DateTime");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
    }
}
