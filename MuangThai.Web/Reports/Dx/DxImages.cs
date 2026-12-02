using DevExpress.XtraPrinting.Drawing;

namespace MuangThai.Web.Reports.Dx
{
    /// <summary>
    /// รูปที่เดิมฝังใน .resx (เป็น System.Drawing.Bitmap ใช้ได้เฉพาะ Windows) แตกเป็นไฟล์ใน Reports/Dx/Images
    /// แล้วโหลดผ่าน DevExpress ImageSource ที่ทำงานข้ามแพลตฟอร์ม
    /// </summary>
    internal static class DxImages
    {
        public static ImageSource Load(string fileName)
            => ImageSource.FromFile(Path.Combine(AppContext.BaseDirectory, "Reports", "Dx", "Images", fileName));
    }
}
