using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class OrderStatus
{
    public int BrokerID { get; set; }
    public char StatusCode { get; set; }
    public string? StatusName { get; set; }
}
