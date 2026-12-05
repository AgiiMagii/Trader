using System.Collections.Generic;
using Trader.Business.Products;
using Trader.Business.Products.Models;

namespace Trader.Business.Game
{
    public class GameState
    {
        public double PlayerBalance { get; set; }
        public List<InventoryProduct> Inventory { get; set; }
        public Dictionary<string, Trader.Business.Cities.CityMarket> Markets { get; set; }
        public List<InventoryProduct> ToRemove { get; set; }
        public Dictionary<string, int> SoldThisSession { get; set; }
        public string CurrentCity { get; set; }
        public double BestScore { get; set; }

        public GameState()
        {
            PlayerBalance = 500;
            Inventory = new List<InventoryProduct>();
            Markets = new Dictionary<string, Trader.Business.Cities.CityMarket>();
            ToRemove = new List<InventoryProduct>();
            SoldThisSession = new Dictionary<string, int>();
            CurrentCity = "London";
            BestScore = 0;
        }
    }
}
