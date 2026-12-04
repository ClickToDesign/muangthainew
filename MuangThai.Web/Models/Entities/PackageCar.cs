using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PackageCar
{
    public int PackageID { get; set; }
    public int CarModelID { get; set; }
    public virtual CarBrandModel? CarBrandModel { get; set; }
    public virtual PackagePolType? PackagePolType { get; set; }
}
