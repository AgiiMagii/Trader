using System.Collections.Generic;
using Trader.Business.Products;
using Trader.Business.Products.Models;

namespace Trader.Business.Players
{
    public class Player
    {
        public string GameName { get; set; }
        public string SaveFilePath { get; set; }
        public string CurrentCity { get; set; } = "London";
        public double BestScore { get; set; }
        public List<InventoryProduct> Inventory { get; set; } = new List<InventoryProduct>();
        public List<InventoryProduct> ToRemove { get; set; } = new List<InventoryProduct>();
    }
}
