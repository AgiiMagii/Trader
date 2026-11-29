using Trader.Business.Products;

namespace Trader.Business.Pricing
{
    public class PricingService
    {
        public decimal CalculateBuyCost(decimal price, int quantity)
        {
            return price * quantity;
        }

        public decimal CalculateDiscountedSellPrice(decimal basePrice, Freshness freshness, int quantity)
        {
            if (quantity <= 0)
                return 0m;

            decimal discountedPrice = basePrice * quantity * 0.8m; // -20% for all products
            switch (freshness)
            {
                case Freshness.Normal:
                    discountedPrice *= 0.85m; // -15%
                    break;
                case Freshness.Expired:
                    discountedPrice *= 0.50m; // -50%
                    break;
                case Freshness.Rotten:
                    discountedPrice = 0m; // worthless
                    break;
            }
            return discountedPrice;
        }
    }
}
