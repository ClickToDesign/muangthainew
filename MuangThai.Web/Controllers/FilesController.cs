using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuangThai.Web.Authentication.Policies;
using MuangThai.Web.Data;
using MuangThai.Web.Services.Interfaces;

namespace MuangThai.Web.Controllers;

/// <summary>ดาวน์โหลดไฟล์เอกสารส่วนบุคคล — ตรวจ Ownership ของใบคำขอเจ้าของไฟล์ทุกครั้ง (เอกสารอยู่นอก wwwroot)</summary>
[Route("api/files")]
[Authorize(Policy = MtiPolicies.Member)]
public class FilesController : Controller
{
    private readonly IFileStorage _storage; private readonly IAuthorizationService _authz;
    public FilesController(IFileStorage storage, IAuthorizationService authz) { _storage = storage; _authz = authz; }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Download(int id)
    {
        using var db = MtiDb.Create();
        var f = db.FileResources.FirstOrDefault(x => x.FileID == id && x.RefTable == "PolicyOrderMTI");
        if (f == null) return NotFound();
        var ownerAgent = db.PolicyOrderMTIs.Where(o => o.PolOrderID == f.RefID).Select(o => (int?)o.AgentID).FirstOrDefault();
        if (ownerAgent == null) return NotFound();
        if (!(await _authz.AuthorizeAsync(User, ownerAgent.Value, MtiPolicies.OrderOwner)).Succeeded) return Forbid();
        var stream = _storage.OpenPrivate(f.FilePath ?? "");
        if (stream == null) return NotFound();
        var name = string.IsNullOrWhiteSpace(f.Description) ? Path.GetFileName(f.FilePath ?? "file") : f.Description;
        var type = Path.GetExtension(name).ToLowerInvariant() switch { ".pdf" => "application/pdf", ".png" => "image/png", ".jpg" or ".jpeg" => "image/jpeg", _ => "application/octet-stream" };
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(stream, type, name);
    }
}
