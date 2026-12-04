using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class District
{
    public int DistID { get; set; }
    public string DistName { get; set; } = string.Empty;
    public int ProvID { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<SubDistrict> SubDistricts { get; set; } = new List<SubDistrict>();
    public virtual Broker? Broker { get; set; }
    public virtual Broker? Broker1 { get; set; }
}
