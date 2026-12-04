using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class WB_SlideHome
{
    public int RowID { get; set; }
    public string? SlideHeadText_1 { get; set; }
    public string? SlideHeadText_2 { get; set; }
    public string? SlideDetailText_1 { get; set; }
    public string? SlideDetailText_2 { get; set; }
    public string? SlidePic { get; set; }
}
