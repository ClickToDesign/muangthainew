using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class SubDistrictConfiguration : IEntityTypeConfiguration<SubDistrict>
{
    public void Configure(EntityTypeBuilder<SubDistrict> e)
    {
        e.ToTable("SubDistrict", "dbo");
        e.HasKey(x => x.SubDistID);
        e.Property(x => x.SubDistID).ValueGeneratedOnAdd();
        e.Property(x => x.SubDistID).HasColumnType("Int");
        e.Property(x => x.SubDistName).HasColumnType("VarChar(50)");
        e.Property(x => x.ZipCode).HasColumnType("VarChar(5)");
        e.Property(x => x.DistID).HasColumnType("Int");
        e.Property(x => x.ProvID).HasColumnType("Int");
        e.Property(x => x.BrokerID).HasColumnType("Int");
        e.Property(x => x.CreateBy).HasColumnType("Int");
        e.Property(x => x.CreateDate).HasColumnType("DateTime");
        e.Property(x => x.UpdateBy).HasColumnType("Int");
        e.Property(x => x.UpdateDate).HasColumnType("DateTime");
        e.HasOne(x => x.Broker).WithMany(x => x.SubDistricts).HasForeignKey(x => x.BrokerID).HasPrincipalKey(x => x.BrokerID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.District).WithMany(x => x.SubDistricts).HasForeignKey(x => x.DistID).HasPrincipalKey(x => x.DistID).OnDelete(DeleteBehavior.NoAction);
        e.HasOne(x => x.Province).WithMany(x => x.SubDistricts).HasForeignKey(x => x.ProvID).HasPrincipalKey(x => x.ProvID).OnDelete(DeleteBehavior.NoAction);
    }
}
