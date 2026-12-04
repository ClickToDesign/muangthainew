using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class WB_Contact
{
    public int RowID { get; set; }
    public string? CompName { get; set; }
    public string? Address_1 { get; set; }
    public string? Address_2 { get; set; }
    public string? Telephone { get; set; }
    public string? Email { get; set; }
    public string? OfficeTime_1 { get; set; }
    public string? OfficeTime_2 { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
}
