using System;
using System.Collections.Generic;

namespace MuangThai.Web.Models
{
    public class MTI_HolidayRequest
    {
        public int calendarYear { get; set; }
        public int calendarMonth { get; set; }
    }

    public class MTI_HolidayItem
    {
        public DateTime holidayDate { get; set; }
        public string holidayDescription { get; set; }
    }

    public class MTI_HolidayResponse
    {
        public List<MTI_HolidayItem> data { get; set; }
    }

    public class MTI_HolidayClientItem
    {
        public string date { get; set; }
        public string description { get; set; }
    }
}
