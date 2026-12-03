using System.Collections.Generic;
using System.Linq;
using Trader.Business.Products;
using Trader.Business.Products.Models;

namespace Trader.Business.Cities
{
    public class CityService
    {
        private readonly ProductFactory productFactory;

        public CityService(ProductFactory productFactory)
        {
            this.productFactory = productFactory;
        }

        public CityMarket CreateMarket(int sellCount, int wantCount, decimal progress = decimal.MaxValue)
        {
            return new CityMarket
            {
                Sells = productFactory.CreateMarketProducts(sellCount, progress),
                Wants = productFactory.CreateWantedProducts(wantCount, progress)
            };
        }

        public CityMarket GetOrCreateMarket(Dictionary<string, CityMarket> markets, string city, int sellCount, int wantCount, decimal progress)
        {
            if (!markets.TryGetValue(city, out CityMarket market) || market == null || market.Sells.Count == 0)
            {
                market = CreateMarket(sellCount, wantCount, progress);
                markets[city] = market;
            }
            return market;
        }

        public void EnsureMarkets(Dictionary<string, CityMarket> markets, IEnumerable<string> cities, int sellCount, int wantCount, decimal progress)
        {
            foreach (string city in cities)
                GetOrCreateMarket(markets, city, sellCount, wantCount, progress);
        }

        public void ReplenishExcept(Dictionary<string, CityMarket> markets, IEnumerable<string> cities, string keepCity, int sellCount, int wantCount, decimal progress)
        {
            foreach (string city in cities)
            {
                if (city != keepCity)
                    markets[city] = CreateMarket(sellCount, wantCount, progress);
            }
        }

        public MarketProduct FindSell(CityMarket market, string productName)        
        {
            return market.Sells.FirstOrDefault(o => o.Name == productName);
        }

        public MarketProduct FindWant(CityMarket market, string productName)
        {
            return market.Wants.FirstOrDefault(o => o.Name == productName);
        }

        public int GetRemainingDemand(CityMarket market, string productName)
        {
            return FindWant(market, productName)?.MaxDemand ?? 0;
        }

        public void RegisterPurchase(MarketProduct offer, int quantity)
        {
            offer.Quantity -= quantity;
        }

        public void RegisterSale(MarketProduct offer, int quantity)
        {
            offer.MaxDemand -= quantity;
        }
    }
}
