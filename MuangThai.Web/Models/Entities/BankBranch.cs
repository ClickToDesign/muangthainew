using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class BankBranch
{
    public int BranchID { get; set; }
    public int BankID { get; set; }
    public string? BranchAlias { get; set; }
    public string? BranchName { get; set; }
    public virtual Bank? Bank { get; set; }
}
