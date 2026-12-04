using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class MT_ZipCode
{
    public int ZipID { get; set; }
    public int DistID { get; set; }
    public string? ZipCode { get; set; }
    public int BrokerID { get; set; }
}
