using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AuthenMenu
{
    public int MenuID { get; set; }
    public string? MenuCode { get; set; }
    public string? MenuName { get; set; }
    public string? MenuLink { get; set; }
    public string? MenuIcon { get; set; }
    public int ParentID { get; set; }
    public int OrderNo { get; set; }
    public bool Active { get; set; }
    public bool IsView { get; set; }
    public bool IsAdd { get; set; }
    public bool IsEdit { get; set; }
    public bool IsDelete { get; set; }
    public char MenuType { get; set; }
    public virtual ICollection<AuthenRoleMenu> AuthenRoleMenus { get; set; } = new List<AuthenRoleMenu>();
}
