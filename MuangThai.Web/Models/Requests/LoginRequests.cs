namespace MuangThai.Web.Models.Requests;

public sealed class MemberLoginRequest { public string Email { get; set; } = ""; public string Password { get; set; } = ""; }
public sealed class AdminLoginRequest { public string Username { get; set; } = ""; public string Password { get; set; } = ""; }
public sealed class LogoutRequest { public string Scope { get; set; } = "all"; }
