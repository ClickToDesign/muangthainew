using Microsoft.AspNetCore.Http;
using MuangThai.Web.Services.FileStorage;

namespace MuangThai.Web.Services.Interfaces;

public interface IFileStorage
{
    string PublicRoot { get; }
    string PrivateRoot { get; }

    /// <summary>พักไฟล์ชั่วคราวภายใต้ uploadKey (ตรวจชนิด/ขนาด/ลายเซ็นไฟล์) คืน metadata</summary>
    Task<TempUploadedFile> SaveTempAsync(string uploadKey, IFormFile file, CancellationToken ct = default);
    void DeleteTemp(string uploadKey);

    /// <summary>บันทึกไฟล์ส่วนตัว คืน path สัมพัทธ์ (เก็บลงฐานข้อมูล) ชื่อไฟล์เป็น GUID เสมอ</summary>
    Task<string> SavePrivateAsync(IFormFile file, string relativeFolder, CancellationToken ct = default);
    /// <summary>คัดลอกไฟล์ชั่วคราวเข้าที่เก็บส่วนตัว คืน path สัมพัทธ์</summary>
    string CommitTemp(TempUploadedFile temp, string relativeFolder);

    /// <summary>เปิดไฟล์ส่วนตัวจาก path ที่เก็บในฐานข้อมูล (รองรับค่าเก่าเช่น /mqadocuments/... และ FileResource/BuyInsure/...) คืน null ถ้าไม่พบหรืออยู่นอกที่เก็บ</summary>
    FileStream? OpenPrivate(string storedPath);
    bool DeletePrivate(string storedPath);
}
