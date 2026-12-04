using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class TaxInvoiceHD
{
    public string HTaxInvCode { get; set; } = string.Empty;
    public string? HTaxInvName { get; set; }
    public virtual ICollection<TaxInvoiceDT> TaxInvoiceDTs { get; set; } = new List<TaxInvoiceDT>();
}
