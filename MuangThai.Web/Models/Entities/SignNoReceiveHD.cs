using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class SignNoReceiveHD
{
    public int RowID { get; set; }
    public string DocNo { get; set; } = string.Empty;
    public DateTime RecDate { get; set; }
    public string InsureCode { get; set; } = string.Empty;
    public string BrokerPayCode { get; set; } = string.Empty;
    public string BrokerCode { get; set; } = string.Empty;
    public string? StaffName { get; set; }
    public string? SignNoFrom { get; set; }
    public string? SignNoTo { get; set; }
    public short? SignNoYear { get; set; }
    public string? PolicyNoFrom { get; set; }
    public string? PolicyNoTo { get; set; }
    public int RecordCount { get; set; }
    public int RecordPay { get; set; }
    public int RecordSale { get; set; }
    public int RecordRet { get; set; }
    public int RecordSend { get; set; }
    public int RecordBal { get; set; }
    public string? Remark { get; set; }
    public string? UserAddCode { get; set; }
    public DateTime? UserAddDate { get; set; }
    public string? UserEditCode { get; set; }
    public DateTime? UserEditDate { get; set; }
    public char? Type { get; set; }
}
