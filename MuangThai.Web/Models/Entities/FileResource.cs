using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class FileResource
{
    public int FileID { get; set; }
    public string? FilePath { get; set; }
    public string? Description { get; set; }
    public int RefID { get; set; }
    public string? RefTable { get; set; }
    public string? RefName { get; set; }
}
