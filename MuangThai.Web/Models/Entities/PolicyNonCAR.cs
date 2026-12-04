using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PolicyNonCAR
{
    public int PolID { get; set; }
    public string? OWNCompany { get; set; }
    public string? OWNContact { get; set; }
    public string? OWNMobile { get; set; }
    public string? OWNPhone { get; set; }
    public string? OWNFax { get; set; }
    public string? OWNEmail { get; set; }
    public string? CTRCompany { get; set; }
    public string? CTRContact { get; set; }
    public string? CTRMobile { get; set; }
    public string? CTRPhone { get; set; }
    public string? CTRFax { get; set; }
    public string? CTREmail { get; set; }
    public string? EGNCompany { get; set; }
    public string? EGNContact { get; set; }
    public string? EGNMobile { get; set; }
    public string? EGNPhone { get; set; }
    public string? EGNFax { get; set; }
    public string? EGNEmail { get; set; }
}
