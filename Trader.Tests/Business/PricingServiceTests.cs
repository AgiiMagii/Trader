using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Pricing;
using Trader.Business.Products;

namespace Trader.Tests.Business
{
    [TestClass]
    public class PricingServiceTests
    {
        private readonly PricingService pricing = new PricingService();

        [TestMethod]
        public void CalculateBuyCost_MultipliesPriceByQuantity()
        {
            Assert.AreEqual(30m, pricing.CalculateBuyCost(10m, 3));
        }

        [TestMethod]
        public void CalculateDiscountedSellPrice_FreshAppliesBasePenaltyOnly()
        {
            Assert.AreEqual(80m, pricing.CalculateDiscountedSellPrice(100m, Freshness.Fresh, 1));
        }

        [TestMethod]
        public void CalculateDiscountedSellPrice_RottenIsWorthless()
        {
            Assert.AreEqual(0m, pricing.CalculateDiscountedSellPrice(100m, Freshness.Rotten, 5));
        }
    }
}
