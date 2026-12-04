using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class MTI_GetBrand
    {
        public string MakeCode { get; set; }
        public string Description { get; set; }
        public string ShortName { get; set; }
        public string LongName { get; set; }
        public string ShortKey { get; set; }
        public string Short72 { get; set; }
        public string Stat { get; set; }
        public string dtCreate { get; set; }
        public string dtModified { get; set; }
        public string cCreateUser { get; set; }
        public string cModifiedUser { get; set; }
    }
}