using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AuthenRoleMenu
{
    public int RoleID { get; set; }
    public int MenuID { get; set; }
    public bool IsView { get; set; }
    public bool IsAdd { get; set; }
    public bool IsEdit { get; set; }
    public bool IsDelete { get; set; }
    public virtual AuthenMenu? AuthenMenu { get; set; }
    public virtual AuthenRole? AuthenRole { get; set; }
}
