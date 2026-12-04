using System;
using System.Collections.Generic;
using System.Linq;

namespace MuangThai.Web.Models
{
    public class CheckPremModel
    {
        public string JobType { set; get; }
        public string CarBody { set; get; }
        public string CarUse { set; get; }
        public string CarBrand { set; get; }
        public string CarBrandName { set; get; }
        public string CarModel { set; get; }
        public string CarModelName { set; get; }
        public string CarYear { set; get; }
        public string CarProv { set; get; }
        public string EngineSize { set; get; }
        public string DoorSize { set; get; }
        public string Transmission { set; get; }
        public string FuelType { set; get; }
        public string SumInsure { set; get; }
        public string[] PolType { set; get; }
        public string SaleType { set; get; }
        public string SaleGroupCode { set; get; }

        public List<FilterItemModel> RenovTypeList { set; get; }
        public List<FilterItemModel> PolTypeList { set; get; }
    }
}