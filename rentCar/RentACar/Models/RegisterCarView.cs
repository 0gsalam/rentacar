using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RentACar.Models
{
    public class RegisterCarView
    {
        public string License { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public string Engine { get; set; }
        public string Coupe { get; set; }
        public Nullable<decimal> Price { get; set; }
        public string ImageName { get; set; }
    }
}