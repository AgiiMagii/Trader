using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trader.Business.Products.Models
{
    public class MarketProduct: Product
    {
        public ProductPriceCategory PriceCategory { get; set; }
        public int MaxDemand { get; set; } = int.MaxValue;
        
    }
}
