using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trader.Business.Products.Models
{
    public class InventoryProduct: Product
    {
        public Freshness Freshness { get; set; }
        public int TicksToExpire { get; set; }
        public decimal PurchasePrice { get; set; }
        public bool BoughtThisVisit { get; set; }

    }
}
