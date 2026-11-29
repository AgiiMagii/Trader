using System.Collections.Generic;
using Trader.Business.Products;

namespace Trader.Business.Players
{
    public class Player
    {
        public string GameName { get; set; }
        public string SaveFilePath { get; set; }
        public string CurrentCity { get; set; } = "London";
        public double BestScore { get; set; }
        public List<Product> Inventory { get; set; } = new List<Product>();
        public List<Product> ToRemove { get; set; } = new List<Product>();
    }
}
