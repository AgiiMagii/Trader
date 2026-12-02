using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Trader.Business.Products.Models;
using Trader.Business.Randomization;

namespace Trader.Business.Products
{
    public class ProductFactory
    {
        private readonly RandomService random;
        private readonly IReadOnlyList<ProductConfig> catalog;
        private readonly ProductRandomProfiles profiles;

        public ProductFactory(RandomService random, IReadOnlyList<ProductConfig> catalog, ProductRandomProfiles profiles)
        {
            this.random = random;
            this.catalog = catalog;
            this.profiles = profiles;
            Validate();
        }

        public List<MarketProduct> CreateMarketProducts(int itemQuantity, decimal progress = decimal.MaxValue)
        {
            var products = new List<MarketProduct>();
            var available = catalog.Where(c => c.UnlockBalance <= progress).ToList();
            int count = Math.Min(itemQuantity, available.Count);

            for (int i = 0; i < count; i++)
            {
                ProductConfig config = random.PickWeighted(available, c => 1);
                available.Remove(config);
                products.Add(CreateMarketProduct(config));
            }
            return products;
        }

        public List<MarketProduct> CreateWantedProducts(int itemQuantity, decimal progress = decimal.MaxValue)
        {
            RequireProfile(profiles.DemandQuantity, nameof(profiles.DemandQuantity));

            var products = CreateMarketProducts(itemQuantity, progress);
            foreach (MarketProduct product in products)
            {
                product.Quantity = 0;
                product.MaxDemand = random.NextInt(profiles.DemandQuantity);
            }
            return products;
        }

        public Freshness GetFreshness()
        {
            Freshness freshness = Freshness.Fresh;
            return freshness;
        }

        public int GetTicksToExpire()
        {
            return random.NextInt(profiles.ExpiryTicks);
        }

        private MarketProduct CreateMarketProduct(ProductConfig config)
        {
            return new MarketProduct
            {
                Type = config.ProductType,
                Name = config.ProductType.ToString(),
                PriceCategory = config.ProductPriceCategory,
                Price = Math.Round((decimal)random.NextDouble(profiles.Prices[config.ProductPriceCategory]), 2),
                Quantity = random.NextInt(profiles.OfferQuantity)
            };
        }

        private void Validate()
        {
            if (catalog == null || catalog.Count == 0)
                throw new InvalidDataException("The product catalog is empty.");

            if (catalog.Select(c => c.ProductType).Distinct().Count() != catalog.Count)
                throw new InvalidDataException("The product catalog contains the same product more than once.");

            foreach (ProductPriceCategory category in catalog.Select(c => c.ProductPriceCategory).Distinct())
            {
                if (profiles.Prices == null || !profiles.Prices.ContainsKey(category))
                    throw new InvalidDataException($"No price profile is configured for category '{category}'.");
            }

            RequireProfile(profiles.OfferQuantity, nameof(profiles.OfferQuantity));
            RequireProfile(profiles.ExpiryTicks, nameof(profiles.ExpiryTicks));
        }

        private static void RequireProfile(RandomProfile profile, string name)
        {
            if (profile == null || profile.Ranges == null || profile.Ranges.Count == 0)
                throw new InvalidDataException($"The random profile '{name}' is missing or empty.");
        }
    }
}
