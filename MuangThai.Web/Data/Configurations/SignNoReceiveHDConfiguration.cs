using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuangThai.Web.Models.Entities;

namespace MuangThai.Web.Data.Configurations;

internal sealed class SignNoReceiveHDConfiguration : IEntityTypeConfiguration<SignNoReceiveHD>
{
    public void Configure(EntityTypeBuilder<SignNoReceiveHD> e)
    {
        e.ToTable("SignNoReceiveHD", "dbo");
        e.HasKey(x => x.DocNo);
        e.Property(x => x.RowID).ValueGeneratedOnAdd();
        e.Property(x => x.RowID).HasColumnType("Int");
        e.Property(x => x.DocNo).ValueGeneratedNever();
        e.Property(x => x.DocNo).HasColumnType("VarChar(20)");
        e.Property(x => x.RecDate).HasColumnType("DateTime");
        e.Property(x => x.InsureCode).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerPayCode).HasColumnType("VarChar(20)");
        e.Property(x => x.BrokerCode).HasColumnType("VarChar(20)");
        e.Property(x => x.StaffName).HasColumnType("VarChar(100)");
        e.Property(x => x.SignNoFrom).HasColumnType("VarChar(13)");
        e.Property(x => x.SignNoTo).HasColumnType("VarChar(13)");
        e.Property(x => x.SignNoYear).HasColumnType("SmallInt");
        e.Property(x => x.PolicyNoFrom).HasColumnType("VarChar(30)");
        e.Property(x => x.PolicyNoTo).HasColumnType("VarChar(30)");
        e.Property(x => x.RecordCount).HasColumnType("Int");
        e.Property(x => x.RecordPay).HasColumnType("Int");
        e.Property(x => x.RecordSale).HasColumnType("Int");
        e.Property(x => x.RecordRet).HasColumnType("Int");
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
