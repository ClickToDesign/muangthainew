using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class FileResourceModel
    {
        public int FileID { get; set; }
        public string FilePath { get; set; }
        public string FileBase { get; set; }
        public string FileType { get; set; }
        public string Description { get; set; }
        public bool Uploading { get; set; }
    }
}