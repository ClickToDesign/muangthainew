using Microsoft.AspNetCore.Authorization;
using MuangThai.Web.Authentication.Claims;
using MuangThai.Web.Authentication.Handlers;

namespace MuangThai.Web.Authentication.Policies;

public static class MtiPolicies
{
    public const string Member = "Member";
    public const string Admin = "Admin";
    public const string Agent = "Agent";
    /// <summary>เห็นใบคำขอ/ข้อเสนอทั้งหมด (UserStatus = 1) หรือผู้ดูแล</summary>
    public const string ViewAll = "ViewAll";
    /// <summary>Resource-level: เจ้าของใบคำขอ (หรือ ViewAll/Admin)</summary>
    public const string OrderOwner = "OrderOwner";

    public static void Register(AuthorizationOptions o)
    {
        o.AddPolicy(Member, p => p.RequireAuthenticatedUser().RequireClaim(MtiClaimTypes.MemID));
        o.AddPolicy(Admin, p => p.RequireAuthenticatedUser().RequireClaim(MtiClaimTypes.UserID));
        o.AddPolicy(Agent, p => p.RequireAuthenticatedUser().RequireClaim(MtiClaimTypes.MemID).RequireClaim(MtiClaimTypes.UserType, "U"));
        o.AddPolicy(ViewAll, p => p.RequireAssertion(c =>
            c.User.HasClaim(MtiClaimTypes.UserID, c.User.FindFirst(MtiClaimTypes.UserID)?.Value ?? "\0") ||
            c.User.HasClaim(MtiClaimTypes.UserStatus, "1")));
        o.AddPolicy(OrderOwner, p => p.AddRequirements(new OrderOwnerRequirement()));
    }
}
