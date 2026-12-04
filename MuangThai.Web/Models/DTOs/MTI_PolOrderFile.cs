using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class MTI_PolOrderFile
    {
        public string FileKey { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        /// <summary>ลิงก์ดาวน์โหลดผ่าน API (ตรวจสิทธิ์เจ้าของ)</summary>
        public string Url { get; set; }
    }
}