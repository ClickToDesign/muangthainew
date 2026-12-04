using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models.Entities;

public partial class AuthenUser
{
    public int UserID { get; set; }
    public string? UserName { get; set; }
    public string Password { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public char UserType { get; set; }
    public char Gender { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public int AgentID { get; set; }
    public int BrokerID { get; set; }
    public char UserStatus { get; set; }
    public bool Active { get; set; }
    public int? CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public int? UpdateBy { get; set; }
    public DateTime? UpdateDate { get; set; }
    public virtual ICollection<AuthenRoleUser> AuthenRoleUsers { get; set; } = new List<AuthenRoleUser>();
}
