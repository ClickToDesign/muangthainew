using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class FileAttachItems
    {
        public string FileCode { get; set; }
        public string FileName { get; set; }
        public string FileGroup { get; set; }
        public string FilePath { get; set; }
        public bool InUse { get; set; }
    }
}