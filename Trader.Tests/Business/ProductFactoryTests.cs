using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Products;
using Trader.Business.Products.Models;
using Trader.Business.Randomization;

namespace Trader.Tests.Business
{
    [TestClass]
    public class ProductFactoryTests
    {
        private static RandomProfile Profile(double min, double max)
        {
            return new RandomProfile { Ranges = new List<WeightedRange> { new WeightedRange { Min = min, Max = max, Weight = 1 } } };
        }

        private static ProductRandomProfiles Profiles()
        {
            return new ProductRandomProfiles
            {
                Prices = new Dictionary<ProductPriceCategory, RandomProfile>
                {
                    { ProductPriceCategory.Low, Profile(5, 10) },
                    { ProductPriceCategory.High, Profile(100, 150) }
                },
                OfferQuantity = Profile(2, 4),
                ExpiryTicks = Profile(1, 3)
            };
        }

        private static List<ProductConfig> Catalog()
        {
            return new List<ProductConfig>
            {
                new ProductConfig { ProductType = ProductType.Carrots, ProductPriceCategory = ProductPriceCategory.Low },
                new ProductConfig { ProductType = ProductType.Cheese, ProductPriceCategory = ProductPriceCategory.High },
                new ProductConfig { ProductType = ProductType.Fish, ProductPriceCategory = ProductPriceCategory.High }
            };
        }

        [TestMethod]
        public void CreateMarketProducts_UsesCategoryPriceBands()
        {
            var factory = new ProductFactory(new RandomService(1), Catalog(), Profiles());
            for (int i = 0; i < 50; i++)
            {
                foreach (var p in factory.CreateMarketProducts(3))
                {
                    if (p.PriceCategory == ProductPriceCategory.Low)
                        Assert.IsTrue(p.Price >= 5 && p.Price <= 10);
                    else
                        Assert.IsTrue(p.Price >= 100 && p.Price <= 150);
                    Assert.IsTrue(p.Quantity >= 2 && p.Quantity <= 4);
                }
            }
        }

        [TestMethod]
        public void CreateMarketProducts_ReturnsUniqueProductsCappedByCatalog()
        {
            var factory = new ProductFactory(new RandomService(2), Catalog(), Profiles());
            var products = factory.CreateMarketProducts(10);
            Assert.AreEqual(3, products.Count);
            Assert.AreEqual(3, products.Select(p => p.Type).Distinct().Count());
        }

        [TestMethod]
        public void GetTicksToExpire_UsesProfile()
        {
            var factory = new ProductFactory(new RandomService(3), Catalog(), Profiles());
            for (int i = 0; i < 50; i++)
            {
                int t = factory.GetTicksToExpire();
                Assert.IsTrue(t >= 1 && t <= 3);
            }
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void Constructor_MissingCategoryProfile_Throws()
        {
            var profiles = Profiles();
            profiles.Prices.Remove(ProductPriceCategory.High);
            new ProductFactory(new RandomService(1), Catalog(), profiles);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDataException))]
        public void Constructor_DuplicateProducts_Throws()
        {
            var catalog = Catalog();
            catalog.Add(catalog[0]);
            new ProductFactory(new RandomService(1), catalog, Profiles());
        }
    }
}
