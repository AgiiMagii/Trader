using System.Collections.Generic;
using Trader.Business.Products.Models;

namespace Trader.Business.Cities
{
    public class CityMarket
    {
        public List<MarketProduct> Sells { get; set; } = new List<MarketProduct>();
        public List<MarketProduct> Wants { get; set; } = new List<MarketProduct>();
    }
}
