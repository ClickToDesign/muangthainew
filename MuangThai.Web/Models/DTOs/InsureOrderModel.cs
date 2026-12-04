using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class InsureOrderModel
    {
        public bool IsMember { get; set; }
        public bool IsAgent { get; set; }
        public string Agent { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string IDCard { get; set; }
        public string TaxNo { get; set; }
        public string Remark { get; set; }
        public bool IsCTP { get; set; }
        public bool IsCompare { get; set; }
        public bool DisCompare { get; set; }
    }
}