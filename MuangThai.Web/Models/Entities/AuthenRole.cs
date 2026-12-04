using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AuthenRole
{
    public int RoleID { get; set; }
    public string? RoleName { get; set; }
    public int BrokerID { get; set; }
    public bool Active { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<AuthenRoleMenu> AuthenRoleMenus { get; set; } = new List<AuthenRoleMenu>();
    public virtual ICollection<AuthenRoleUser> AuthenRoleUsers { get; set; } = new List<AuthenRoleUser>();
    public virtual Broker? Broker { get; set; }
}
