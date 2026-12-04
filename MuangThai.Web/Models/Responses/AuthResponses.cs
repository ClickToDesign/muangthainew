namespace MuangThai.Web.Models.Responses;

public sealed record AuthResult(bool Action, string Message);

public sealed record CurrentUser(bool IsMember, bool IsAdmin, string FullName, string UserType, string UserStatus, int AgentId, string Version, string[] Permissions);
