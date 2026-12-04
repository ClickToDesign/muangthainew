using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class Province
{
    public int ProvID { get; set; }
    public string ProvName { get; set; } = string.Empty;
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<SubDistrict> SubDistricts { get; set; } = new List<SubDistrict>();
    public virtual Broker? Broker { get; set; }
}
