using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CommSetting
{
    public int CommID { get; set; }
    public int ReferID { get; set; }
    public char ReferType { get; set; }
    public int InsureID { get; set; }
    public int PolTypeID { get; set; }
    public char CommType { get; set; }
    public char CalDate { get; set; }
    public virtual ICollection<CommDetail> CommDetails { get; set; } = new List<CommDetail>();
    public virtual Insure? Insure { get; set; }
    public virtual PolicyType? PolicyType { get; set; }
}
