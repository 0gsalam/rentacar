using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RentACar.Models
{
    public class ClientInfo
    {
        public string EGN { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public bool taken { get; set; }
        public int Days { get; set; }
        public double Price { get; set; }
        public double PricePD { get; set; }
        public Nullable<System.DateTime> date_rent { get; set; }
        public Nullable<System.DateTime> date_end { get; set; }
        public bool check { get; set; }
        public string License { get; set; }

    }
}