using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TechScope_Application.Models
{
    public class Products
    {
        public int ProId { get; set; }
        public string ProName { get; set; }
        public string ProImage { get; set; }
        public decimal ProPrice { get; set; }
        public int CatId { get; set; }
        public string ProCategory { get; set; }
    }
}