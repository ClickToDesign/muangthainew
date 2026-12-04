using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class MTI_GetModel
    {
        public string MakeCode { get; set; }
        public string Family { get; set; }
        public string MTIKey { get; set; }
        public string Description { get; set; }
        public string ShortModel { get; set; }
        public string ModelCode { get; set; }
        public string MotorRiskGroup { get; set; }
        public string Stat { get; set; }
        public string dtCreate { get; set; }
        public string dtModified { get; set; }
        public string cCreateUser { get; set; }
        public string cModifiedUser { get; set; }
    }
}