using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace MuangThai.Web.Models.AppClass
{
    /// <summary>จัดการรูปภาพ (ย้ายจาก System.Drawing ไปใช้ ImageSharp เพื่อให้รันได้ทุก OS)</summary>
    public class ImageClass
    {
        public static Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            return Image.Load(imageBytes);
        }

        // ครอบตัดเริ่มจากมุมซ้ายบน
        public static Image CropImage(Image image, int height, int width)
        {
            return CropImage(image, height, width, 0, 0);
        }

        public static Image CropImage(Image image, int height, int width, int startAtX, int startAtY)
        {
            try
            {
                if (image.Height < height) height = image.Height;
                if (image.Width < width) width = image.Width;
                var rect = new Rectangle(startAtX, startAtY, Math.Min(width, image.Width - startAtX), Math.Min(height, image.Height - startAtY));
                image.Mutate(x => x.Crop(rect));
                return image;
            }
            catch (Exception ex)
            {
                throw new Exception("Error cropping image, the error was: " + ex.Message);
            }
        }

        // ย่อให้ใกล้ขนาดที่ต้องการที่สุด แล้วตัดส่วนเกินทิ้ง
        public static Image HardResizeImage(int width, int height, Image image)
        {
            var resized = width > height ? ResizeImage(width, width, image) : ResizeImage(height, height, image);
            return CropImage(resized, height, width);
        }

        public static Image HardResizeImageOver(int width, int height, Image image)
        {
            var resized = width > height ? ResizeImageOver(width, width, image) : ResizeImageOver(height, height, image);
            return CropImage(resized, height, width);
        }

        public static Image ResizeImage(int maxWidth, int maxHeight, Image image)
        {
            int width = image.Width, height = image.Height;
            if (width > height)
            {
                float ratio = (float)width / height;
                width = maxWidth;
                height = Convert.ToInt32(Math.Round(width / ratio));
            }
            else
            {
                float ratio = (float)height / width;
                height = maxHeight;
                width = Convert.ToInt32(Math.Round(height / ratio));
            }
            image.Mutate(x => x.Resize(width, height));
            return image;
        }

        public static Image ResizeImageOver(int maxWidth, int maxHeight, Image image)
        {
            if (image.Width > maxWidth || image.Height > maxHeight)
                return ResizeImage(maxWidth, maxHeight, image);
            return image;
        }
    }
}
