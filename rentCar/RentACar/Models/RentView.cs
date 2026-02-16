using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RentACar.Models
{
    public class RentView
    {
        public string license { get; set; }
        public string brand { get; set; }
        public string model { get; set; }
        public string color { get; set; }
        public string engine { get; set; }
        public string coupe { get; set; }


        private Nullable<decimal> _price;

        public Nullable<decimal> price
        {
            get
            {
                return _price.HasValue ? Math.Round(_price.Value, 0) : (decimal?)null;
            }
            set
            {
                _price = value;
            }
        }
        public string imageName { get; set; }

        public string FormattedPrice
        {
            get
            {
                if (!price.HasValue)
                    return "";

                return price.Value % 1 == 0
                    ? price.Value.ToString("0")
                    : price.Value.ToString("0.##");
            }
        }
    }
}