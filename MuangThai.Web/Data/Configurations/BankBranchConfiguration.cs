using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class BankBranchConfiguration : IEntityTypeConfiguration<BankBranch>
{
    public void Configure(EntityTypeBuilder<BankBranch> e)
    {
        e.ToTable("BankBranch", "dbo");
        e.HasKey(x => x.BranchID);
        e.Property(x => x.BranchID).ValueGeneratedOnAdd();
        e.Property(x => x.BranchID).HasColumnType("Int");
        e.Property(x => x.BankID).HasColumnType("Int");
        e.Property(x => x.BranchAlias).HasColumnType("VarChar(50)");
        e.Property(x => x.BranchName).HasColumnType("VarChar(150)");
        e.HasOne(x => x.Bank).WithMany(x => x.BankBranches).HasForeignKey(x => x.BankID).HasPrincipalKey(x => x.BankID).OnDelete(DeleteBehavior.NoAction);
    }
}
