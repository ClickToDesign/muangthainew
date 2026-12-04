using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class TaxInvoiceDT
{
    public string HTaxInvCode { get; set; } = string.Empty;
    public string DTaxInvCode { get; set; } = string.Empty;
    public string? DTaxInvName { get; set; }
    public virtual TaxInvoiceHD? TaxInvoiceHD { get; set; }
}
