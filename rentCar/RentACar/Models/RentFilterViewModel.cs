using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RentACar.Models
{
    public class RentFilterViewModel
    {
        // Selected values
        public string Brand { get; set; }
        public string Color { get; set; }
        public string BodyType { get; set; }
        public string Engine { get; set; }

        // Dropdown options
        public List<string> Brands { get; set; }
        public List<string> Colors { get; set; }
        public List<string> BodyTypes { get; set; }
        public List<string> Engines { get; set; }

        // Result
        public List<UnrentedView> Cars { get; set; }
    }
}