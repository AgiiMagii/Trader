using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trader.Business.Products.Models;

namespace Trader.Business.Cities
{
    public class City
    {
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public int ItemCount { get; set; } = 6;
        public List<MarketProduct> Offers { get; set; } = new List<MarketProduct>();
    }
}
