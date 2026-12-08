using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Cities;
using Trader.Business.Products;
using Trader.Business.Products.Models;
using Trader.Business.Randomization;

namespace Trader.Tests.Business
{
    [TestClass]
    public class CityMarketPersistenceTests
    {
        private static RandomProfile Profile(double min, double max)
        {
            return new RandomProfile { Ranges = new List<WeightedRange> { new WeightedRange { Min = min, Max = max, Weight = 1 } } };
        }

        private static CityService Create()
        {
            var profiles = new ProductRandomProfiles
            {
                Prices = new Dictionary<ProductPriceCategory, RandomProfile> { { ProductPriceCategory.Low, Profile(5, 10) } },
                OfferQuantity = Profile(1, 5),
                DemandQuantity = Profile(1, 5),
                ExpiryTicks = Profile(1, 2)
            };
            var catalog = new List<ProductConfig>
            {
                new ProductConfig { ProductType = ProductType.Carrots, ProductPriceCategory = ProductPriceCategory.Low },
                new ProductConfig { ProductType = ProductType.Fish, ProductPriceCategory = ProductPriceCategory.Low }
            };
            return new CityService(new ProductFactory(new RandomService(7), catalog, profiles));
        }

        [TestMethod]
        public void GetOrCreateMarket_ReturnsSameMarketOnRepeat()
        {
            var service = Create();
            var markets = new Dictionary<string, CityMarket>();
            var first = service.GetOrCreateMarket(markets, "A", 2, 2, 0);
            Assert.AreSame(first, service.GetOrCreateMarket(markets, "A", 2, 2, 0));
        }

        [TestMethod]
        public void ReplenishExcept_KeepsChosenCityOnly()
        {
            var service = Create();
            var markets = new Dictionary<string, CityMarket>();
            var cities = new[] { "A", "B", "C" };
            service.EnsureMarkets(markets, cities, 2, 2, 0);
            var a = markets["A"];
            var b = markets["B"];

            service.ReplenishExcept(markets, cities, "A", 2, 2, 0);

            Assert.AreSame(a, markets["A"]);
            Assert.AreNotSame(b, markets["B"]);
        }
    }
}
