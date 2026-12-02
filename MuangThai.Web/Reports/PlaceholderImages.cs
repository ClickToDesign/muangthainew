using MuangThai.Web.Infrastructure;
using MuangThai.Web.Models.DB;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MuangThai.Web.Reports
{
    /// <summary>สร้างรูปตัวอย่างสำหรับไฟล์ที่ฐานข้อมูลอ้างถึงแต่ไม่มีใน wwwroot (ใช้ตอนพัฒนา/ทดสอบ แทนรูปจริงด้วยการวางไฟล์ทับ)</summary>
    public static class PlaceholderImages
    {
        public static void Run()
        {
            PdfFonts.Ensure();
            using var db = new LinqDataClassesDataContext();
            var items = new List<(string Path, string Title, int W, int H)>();
            items.AddRange(db.WB_News.AsEnumerable().Select(x => (x.NewsPic, x.NewsHeader, 480, 341)));
            items.AddRange(db.WB_WhyMakeCTs.AsEnumerable().Select(x => (x.Picture, x.TextHeader, 308, 284)));
            items.AddRange(db.WB_SlideHomes.AsEnumerable().Select(x => (x.SlidePic, x.SlideHeadText_1, 960, 382)));
            items.AddRange(db.WB_InsureCompanies.AsEnumerable().Select(x => (x.LogoPath, x.CompName, 240, 120)));

            int made = 0;
            foreach (var (path, title, w, h) in items)
            {
                if (string.IsNullOrWhiteSpace(path)) continue;
                var full = AppHttp.MapPath("~/" + path);
                if (File.Exists(full)) continue;
                Directory.CreateDirectory(Path.GetDirectoryName(full)!);
                var bytes = Document.Create(d => d.Page(p =>
                {
                    p.Size(w, h);
                    p.Margin(0);
                    p.DefaultTextStyle(t => t.FontFamily(PdfFonts.Family).FontColor(Colors.White));
                    p.Content().Background(Colors.Blue.Darken3).Padding(Math.Max(10, w / 20)).Column(c =>
                    {
                        c.Item().Text("ภาพตัวอย่าง").FontSize(Math.Max(9, w / 28f)).FontColor(Colors.Blue.Lighten4);
                        c.Item().PaddingTop(6).Text(title ?? "").Bold().FontSize(Math.Max(11, w / 18f));
                    });
                })).GenerateImages(new ImageGenerationSettings { ImageFormat = ImageFormat.Jpeg, ImageCompressionQuality = ImageCompressionQuality.High, RasterDpi = 72 }).First();
                File.WriteAllBytes(full, bytes);
                made++;
            }
            Console.WriteLine($"สร้างรูปตัวอย่าง {made} ไฟล์");
        }
    }
}
