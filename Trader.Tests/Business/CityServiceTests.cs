using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Cities;
using Trader.Business.Products;
using Trader.Business.Products.Models;
using Trader.Business.Randomization;

namespace Trader.Tests.Business
{
    [TestClass]
    public class CityServiceTests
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
                OfferQuantity = Profile(2, 4),
                DemandQuantity = Profile(3, 5),
                ExpiryTicks = Profile(1, 3)
            };
            var catalog = new List<ProductConfig>
            {
                new ProductConfig { ProductType = ProductType.Carrots, ProductPriceCategory = ProductPriceCategory.Low },
                new ProductConfig { ProductType = ProductType.Fish, ProductPriceCategory = ProductPriceCategory.Low }
            };
            return new CityService(new ProductFactory(new RandomService(1), catalog, profiles));
        }

        [TestMethod]
        public void CreateMarket_WantsHaveFiniteDemand()
        {
            var market = Create().CreateMarket(2, 2);
            Assert.AreEqual(2, market.Sells.Count);
            Assert.AreEqual(2, market.Wants.Count);
            foreach (var w in market.Wants)
                Assert.IsTrue(w.MaxDemand >= 3 && w.MaxDemand <= 5);
        }

        [TestMethod]
        public void RegisterSale_ReducesDemandOnly()
        {
            var service = Create();
            var market = service.CreateMarket(2, 2);
            var want = market.Wants[0];
            int before = service.GetRemainingDemand(market, want.Name);
            service.RegisterSale(want, 1);
            Assert.AreEqual(before - 1, service.GetRemainingDemand(market, want.Name));
        }

        [TestMethod]
        public void GetRemainingDemand_UnknownProductIsZero()
        {
            Assert.AreEqual(0, Create().GetRemainingDemand(new CityMarket(), "Nothing"));
        }
    }
}
