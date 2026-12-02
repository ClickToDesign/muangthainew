using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class FilterItemModel
    {
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string ItemAlias { get; set; }
        public bool ItemChecked { get; set; }
        public bool ItemStatus { get; set; }
    }
}