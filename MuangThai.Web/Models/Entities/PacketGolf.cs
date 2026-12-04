using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class PacketGolf
{
    public int RowID { get; set; }
    public string PackCode { get; set; } = string.Empty;
    public decimal HoleGroup { get; set; }
    public decimal HoleOther { get; set; }
    public decimal GolfPiece { get; set; }
    public decimal GolfAccident { get; set; }
    public decimal Third { get; set; }
    public decimal Personal { get; set; }
    public virtual PacketPolType? PacketPolType { get; set; }
}
