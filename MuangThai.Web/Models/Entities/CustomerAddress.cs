using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class CustomerAddress
{
    public int CustAddrID { get; set; }
    public int? CustID { get; set; }
    public string? HouseNo { get; set; }
    public string? Building { get; set; }
    public string? VillageNo { get; set; }
    public string? VillageName { get; set; }
    public string? Lane { get; set; }
    public string? Road { get; set; }
    public string? SubDist { get; set; }
    public string? District { get; set; }
    public string? Province { get; set; }
    public string? ZipCode { get; set; }
    public virtual Customer? Customer { get; set; }
}
