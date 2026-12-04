using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class DocFormatInUseModel
    {
        public string DocTable { get; set; }
        public string DocFormat { get; set; }
        public int StartValue { get; set; }
        public string NumMonth { get; set; }
        public string NumYear { get; set; }
        public string YearType { get; set; }
        public bool FixAuto { get; set; }
    }
}