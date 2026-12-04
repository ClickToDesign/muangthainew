using Microsoft.AspNetCore.Authorization;
using MuangThai.Web.Authentication.Claims;

namespace MuangThai.Web.Authentication.Handlers;

public sealed class OrderOwnerRequirement : IAuthorizationRequirement { }

/// <summary>ผู้ขอเข้าถึงเอกสาร: Admin, ผู้ใช้ UserStatus=1, หรือเจ้าของ (AgentID ตรงกับใบคำขอ/ใบเสนอราคา)</summary>
public sealed class OrderOwnerHandler : AuthorizationHandler<OrderOwnerRequirement, int>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, OrderOwnerRequirement requirement, int ownerAgentId)
    {
        var u = context.User;
        if (u.HasClaim(c => c.Type == MtiClaimTypes.UserID) || u.HasClaim(MtiClaimTypes.UserStatus, "1"))
            context.Succeed(requirement);
        else if (u.HasClaim(c => c.Type == MtiClaimTypes.MemID) &&
                 int.TryParse(u.FindFirst(MtiClaimTypes.AgentID)?.Value, out var agent) && agent == ownerAgentId && agent != 0)
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
