using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class SignNoReturnDTConfiguration : IEntityTypeConfiguration<SignNoReturnDT>
{
    public void Configure(EntityTypeBuilder<SignNoReturnDT> e)
    {
        e.ToTable("SignNoReturnDT", "dbo");
        e.HasNoKey();
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.SignNo).HasColumnType("VarChar(13)");
        e.Property(x => x.PolicyNo).HasColumnType("VarChar(30)");
        e.Property(x => x.InsureCode).HasColumnType("VarChar(20)");
        e.Property(x => x.ReturnFlag).HasColumnType("Char(2)");
        e.Property(x => x.Costs).HasColumnType("Money");
        e.Property(x => x.FlagCode).HasColumnType("Char(2)");
        e.Property(x => x.FlagDoc).HasColumnType("VarChar(20)");
        e.Property(x => x.Remark).HasColumnType("Text");
    }
}
