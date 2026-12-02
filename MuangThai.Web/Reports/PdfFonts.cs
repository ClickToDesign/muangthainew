using MuangThai.Web.Infrastructure;
using QuestPDF.Drawing;
using QuestPDF.Infrastructure;

namespace MuangThai.Web.Reports
{
    /// <summary>ลงทะเบียนฟอนต์ไทย (Sarabun, OFL) ที่แนบมากับแอป เพื่อไม่ต้องพึ่งฟอนต์ของเครื่องเซิร์ฟเวอร์</summary>
    public static class PdfFonts
    {
        public const string Family = "Sarabun";
        private static bool _ready;
        private static readonly object Lock = new();

        public static void Ensure()
        {
            lock (Lock)
            {
                if (_ready) return;
                QuestPDF.Settings.License = LicenseType.Community;
                foreach (var f in new[] { "Sarabun-Regular.ttf", "Sarabun-Bold.ttf" })
                    FontManager.RegisterFont(File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fonts", f)));
                _ready = true;
            }
        }
    }
}
