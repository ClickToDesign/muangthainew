using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CommDetail
{
    public int RowID { get; set; }
    public int CommID { get; set; }
    public int CountDay { get; set; }
    public char CommReceiveType { get; set; }
    public decimal CommReceiveAmount { get; set; }
    public char CommExcessType { get; set; }
    public decimal CommExcessAmount { get; set; }
    public char CommIssueType { get; set; }
    public decimal CommIssueAmount { get; set; }
    public char CommOnlineType { get; set; }
    public decimal CommOnlineAmount { get; set; }
    public virtual CommSetting? CommSetting { get; set; }
}
