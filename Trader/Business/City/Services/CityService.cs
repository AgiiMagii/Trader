using System.Collections.Generic;
using System.Linq;
using Trader.Business.Products;

namespace Trader.Business.Cities
{
    public class CityService
    {
        public const int DefaultOfferCount = 6;

        public void FillOffers(List<Product> offers, int count = DefaultOfferCount)
        {
            HashSet<string> usedNames = new HashSet<string>(offers.Select(p => p.Name));
            while (offers.Count < count)
            {
                Product product = new Product(true);
                if (usedNames.Add(product.Name))
                {
                    offers.Add(product);
                }
            }
        }

        public Product FindOffer(List<Product> offers, string productName)
        {
            return offers.FirstOrDefault(p => p.Name == productName);
        }

        public int GetRemainingDemand(Product offer)
        {
            return offer.MaxDemand;
        }

        public void RegisterPurchase(Product offer, int quantity)
        {
            offer.Quantity -= quantity;
        }

        public void RegisterSale(Product offer, int quantity)
        {
            offer.MaxDemand -= quantity;
        }
    }
}
