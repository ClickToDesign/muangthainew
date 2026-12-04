using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class SignNoSendHD
{
    public int RowID { get; set; }
    public string DocNo { get; set; } = string.Empty;
    public DateTime SendDate { get; set; }
    public string? StaffName { get; set; }
    public string? BrokerPayCode { get; set; }
    public string? BrokerCode { get; set; }
    public int RecordCount { get; set; }
    public int RecordRet { get; set; }
    public int RecordSal { get; set; }
    public int RecordDem { get; set; }
    public int RecordDis { get; set; }
    public string? Remark { get; set; }
    public string? UserAddCode { get; set; }
    public DateTime? UserAddDate { get; set; }
    public string? UserEditCode { get; set; }
    public DateTime? UserEditDate { get; set; }
    public char? Type { get; set; }
}
