using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MuangThai.Web.Configuration;
using MuangThai.Web.Services.FileStorage;

namespace MuangThai.Tests;

public class StorageTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "mti-" + Guid.NewGuid().ToString("N"));
    private PrivateFileStorage Create() => new(Options.Create(new StorageOptions { PublicRoot = _root + "/pub", PrivateRoot = _root + "/priv", TempRoot = _root + "/tmp" }),
        new FakeEnv(_root));
    public void Dispose() { if (Directory.Exists(_root)) Directory.Delete(_root, true); }

    private static IFormFile File(string name, byte[] data) => new FormFile(new MemoryStream(data), 0, data.Length, "f", name);

    [Theory]
    [InlineData("../../etc/passwd")]
    [InlineData("/mqadocuments/../../secret.txt")]
    [InlineData("C:\\Windows\\win.ini")]
    public void OpenPrivate_RejectsPathsOutsideRoot(string stored) => Assert.Null(Create().OpenPrivate(stored));

    [Fact]
    public async Task SavePrivate_StoresWithGuidName_AndRoundTrips()
    {
        var s = Create();
        var rel = await s.SavePrivateAsync(File("../evil.pdf", new byte[] { 0x25, 0x50, 0x44, 0x46, 1, 2 }), "PolicyOrder/1");
        Assert.DoesNotContain("evil", rel);
        using var fs = s.OpenPrivate("mqadocuments/" + rel);
        Assert.NotNull(fs);
        Assert.True(s.DeletePrivate("mqadocuments/" + rel));
    }

    [Theory]
    [InlineData("a.exe")]
    [InlineData("a.pdf")]   // เนื้อหาไม่ใช่ PDF
    public async Task SavePrivate_RejectsBadExtensionOrSignature(string name)
        => await Assert.ThrowsAsync<InvalidOperationException>(() => Create().SavePrivateAsync(File(name, new byte[] { 1, 2, 3, 4, 5 }), "x"));

    private sealed class FakeEnv : Microsoft.AspNetCore.Hosting.IWebHostEnvironment
    {
        public FakeEnv(string root) { ContentRootPath = root; }
        public string ApplicationName { get; set; } = "t"; public Microsoft.Extensions.FileProviders.IFileProvider WebRootFileProvider { get; set; } = null!;
        public string WebRootPath { get; set; } = ""; public string EnvironmentName { get; set; } = "Test";
        public string ContentRootPath { get; set; } public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
    }
}
