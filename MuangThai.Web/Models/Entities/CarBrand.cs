using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CarBrand
{
    public int CarBrandID { get; set; }
    public string CarBrandCode { get; set; } = string.Empty;
    public string CarBrandName { get; set; } = string.Empty;
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<CarBrandModel> CarBrandModels { get; set; } = new List<CarBrandModel>();
}
