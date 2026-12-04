using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class EndDorConfiguration : IEntityTypeConfiguration<EndDor>
{
    public void Configure(EntityTypeBuilder<EndDor> e)
    {
        e.ToTable("EndDors", "dbo");
        e.HasKey(x => x.PolID);
        e.Property(x => x.PolID).ValueGeneratedNever();
        e.Property(x => x.PolID).HasColumnType("Int");
        e.Property(x => x.EndDorsCode).HasColumnType("VarChar(20)");
        e.Property(x => x.EndDorsDate).HasColumnType("Date");
        e.Property(x => x.EndDorsName).HasColumnType("VarChar(150)");
        e.Property(x => x.NotisCode).HasColumnType("VarChar(20)");
        e.Property(x => x.NotisDate).HasColumnType("Date");
        e.Property(x => x.NotisName).HasColumnType("VarChar(150)");
        e.Property(x => x.NotisRecCode).HasColumnType("VarChar(20)");
        e.Property(x => x.NotisRecDate).HasColumnType("Date");
        e.Property(x => x.NotisRecName).HasColumnType("VarChar(150)");
        e.Property(x => x.CancelCost).HasColumnType("Decimal(18,2)");
        e.Property(x => x.TaxReturn).HasColumnType("Decimal(18,2)");
        e.HasOne(x => x.Policy).WithMany(x => x.EndDor).HasForeignKey(x => x.PolID).HasPrincipalKey(x => x.PolID).OnDelete(DeleteBehavior.NoAction);
    }
}
