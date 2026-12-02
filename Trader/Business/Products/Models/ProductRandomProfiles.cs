using System.Collections.Generic;
using Trader.Business.Randomization;

namespace Trader.Business.Products.Models
{
    public class ProductRandomProfiles
    {
        public Dictionary<ProductPriceCategory, RandomProfile> Prices { get; set; } = new Dictionary<ProductPriceCategory, RandomProfile>();
        public RandomProfile OfferQuantity { get; set; } = new RandomProfile();
        public RandomProfile DemandQuantity { get; set; } = new RandomProfile();
        public RandomProfile ExpiryTicks { get; set; } = new RandomProfile();
    }
}
