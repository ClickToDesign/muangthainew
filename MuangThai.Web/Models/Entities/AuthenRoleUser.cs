using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AuthenRoleUser
{
    public int RoleID { get; set; }
    public int UserID { get; set; }
    public virtual AuthenRole? AuthenRole { get; set; }
    public virtual AuthenUser? AuthenUser { get; set; }
}
