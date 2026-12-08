using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Products;
using Trader.Business.Products.Models;
using Trader.Business.Randomization;
using Trader.Business.Travel;
using Trader.Business.Travel.Models;

namespace Trader.Tests.Business
{
    [TestClass]
    public class UnlockProgressionTests
    {
        private static RandomProfile Profile(double min, double max)
        {
            return new RandomProfile { Ranges = new List<WeightedRange> { new WeightedRange { Min = min, Max = max, Weight = 1 } } };
        }

        [TestMethod]
        public void CreateMarketProducts_ExcludesLockedProducts()
        {
            var profiles = new ProductRandomProfiles
            {
                Prices = new Dictionary<ProductPriceCategory, RandomProfile> { { ProductPriceCategory.Low, Profile(5, 10) } },
                OfferQuantity = Profile(1, 2),
                DemandQuantity = Profile(1, 2),
                ExpiryTicks = Profile(1, 2)
            };
            var catalog = new List<ProductConfig>
            {
                new ProductConfig { ProductType = ProductType.Carrots, ProductPriceCategory = ProductPriceCategory.Low },
                new ProductConfig { ProductType = ProductType.Fish, ProductPriceCategory = ProductPriceCategory.Low, UnlockBalance = 500 }
            };
            var factory = new ProductFactory(new RandomService(1), catalog, profiles);

            Assert.AreEqual(1, factory.CreateMarketProducts(5, 100).Count);
            Assert.AreEqual(ProductType.Carrots, factory.CreateMarketProducts(5, 100).Single().Type);
            Assert.AreEqual(2, factory.CreateMarketProducts(5, 500).Count);
        }

        [TestMethod]
        public void IsUnlocked_ComparesAgainstProgress()
        {
            var service = new TravelService(new TravelConfig
            {
                Cities = new List<CityLocation>
                {
                    new CityLocation { Name = "A" },
                    new CityLocation { Name = "B", UnlockBalance = 1000 }
                }
            });
            Assert.IsTrue(service.IsUnlocked("A", 0));
            Assert.IsFalse(service.IsUnlocked("B", 999));
            Assert.IsTrue(service.IsUnlocked("B", 1000));
            Assert.IsFalse(service.IsUnlocked("Nowhere", 1000000));
        }
    }
}
