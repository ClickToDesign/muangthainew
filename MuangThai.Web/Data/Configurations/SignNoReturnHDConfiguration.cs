using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class SignNoReturnHDConfiguration : IEntityTypeConfiguration<SignNoReturnHD>
{
    public void Configure(EntityTypeBuilder<SignNoReturnHD> e)
    {
        e.ToTable("SignNoReturnHD", "dbo");
        e.HasKey(x => x.DocNo);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.DocNo).ValueGeneratedNever();
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.ReturnDate).HasColumnType("DateTime");
        e.Property(x => x.StaffName).HasColumnType("VarChar(100)");
        e.Property(x => x.AgentCode).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.RecordCount).HasColumnType("Int");
        e.Property(x => x.RecordRet).HasColumnType("Int");
        e.Property(x => x.RecordSal).HasColumnType("Int");
        e.Property(x => x.RecordDem).HasColumnType("Int");
        e.Property(x => x.RecordDis).HasColumnType("Int");
        e.Property(x => x.RecordPay).HasColumnType("Int");
        e.Property(x => x.RecordSale).HasColumnType("Int");
        e.Property(x => x.RecordSend).HasColumnType("Int");
        e.Property(x => x.RecordBal).HasColumnType("Int");
        e.Property(x => x.Remark).HasColumnType("Text");
        e.Property(x => x.UserAddCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserAddDate).HasColumnType("DateTime");
        e.Property(x => x.UserEditCode).HasColumnType("VarChar(20)");
        e.Property(x => x.UserEditDate).HasColumnType("DateTime");
        e.Property(x => x.Type).HasColumnType("Char(1)");
    }
}
