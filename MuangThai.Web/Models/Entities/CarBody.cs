using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CarBody
{
    public int CarBodyID { get; set; }
    public string CarBodyCode { get; set; } = string.Empty;
    public string? CarBodyName { get; set; }
    public int BrokerID { get; set; }
    public int? CreateBy { get; set; }
    public DateTime CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<CarCodeCP> CarCodeCPs { get; set; } = new List<CarCodeCP>();
    public virtual ICollection<CarCodeMT> CarCodeMTs { get; set; } = new List<CarCodeMT>();
}
