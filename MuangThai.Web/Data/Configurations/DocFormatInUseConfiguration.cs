using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class DocFormatInUseConfiguration : IEntityTypeConfiguration<DocFormatInUse>
{
    public void Configure(EntityTypeBuilder<DocFormatInUse> e)
    {
        e.ToTable("DocFormatInUses", "dbo");
        e.HasKey(x => new { x.BrokerID, x.DocTable });
        e.Property(x => x.BrokerID).ValueGeneratedNever();
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.DocTable).ValueGeneratedNever();
        e.Property(x => x.DocTable).HasColumnType("VarChar(30)");
        e.Property(x => x.DocFormat).HasColumnType("VarChar(20)");
        e.Property(x => x.StartValue).HasColumnType("Int");
        e.Property(x => x.NumMonth).HasColumnType("VarChar(2)");
        e.Property(x => x.NumYear).HasColumnType("VarChar(2)");
        e.Property(x => x.YearType).HasColumnType("VarChar(1)");
        e.Property(x => x.FixAuto).HasColumnType("Bit");
        e.HasOne(x => x.Broker).WithMany(x => x.DocFormatInUses).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
    }
}
