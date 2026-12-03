using System;
using System.Collections.Generic;
using System.Linq;
using Trader.Business.Products.Models;
using Trader.UI.Messages;

namespace Trader.Business.Products
{
    public class ProductService
    {
        private readonly Random random = new Random();
        private readonly ProductFactory productFactory;

        public ProductService(ProductFactory productFactory)
        {
            this.productFactory = productFactory;
        }

        public InventoryProduct Find(List<InventoryProduct> inventory, string productName)
        {
            return inventory.FirstOrDefault(p => p.Name == productName);
        }

        public MarketProduct FindOffer(List<MarketProduct> offers, string productName)
        {
            return offers.FirstOrDefault(p => p.Name == productName);
        }

        public InventoryProduct FindForSale(List<InventoryProduct> inventory, string productName)
        {
            return inventory
                .Where(p => p.Name == productName && !p.BoughtThisVisit)
                .OrderBy(p => p.Freshness)
                .ThenBy(p => p.TicksToExpire)
                .FirstOrDefault();
        }

        public bool HasProducts(List<InventoryProduct> inventory)
        {
            return inventory.Count > 0 && inventory.Any(item => item.Quantity > 0);
        }

        public bool CanAdd(List<InventoryProduct> inventory, string productName, int capacity)
        {
            return inventory.Count < capacity || inventory.Any(p => p.Name == productName && p.BoughtThisVisit);
        }

        public void AddPurchased(List<InventoryProduct> inventory, MarketProduct offer, int quantity)
        {
            InventoryProduct existing = inventory.FirstOrDefault(p =>
                p.Name == offer.Name && p.BoughtThisVisit);

            if (existing != null)
            {
                existing.PurchasePrice = (existing.PurchasePrice * existing.Quantity + offer.Price * quantity) / (existing.Quantity + quantity);
                existing.Quantity += quantity;
            }
            else
            {
                inventory.Add(new InventoryProduct()
                {
                    Name = offer.Name,
                    Quantity = quantity,
                    PurchasePrice = offer.Price,
                    BoughtThisVisit = true,
                    Freshness = productFactory.GetFreshness(),
                    TicksToExpire = productFactory.GetTicksToExpire(),
                    Type = offer.Type,
                });
            }
        }

        public void Remove(List<InventoryProduct> inventory, InventoryProduct product)
        {
            inventory.Remove(product);
        }

        public List<GameMessage> AgeProducts(List<InventoryProduct> inventory, List<InventoryProduct> toRemove)
        {
            toRemove.Clear();
            foreach (var item in inventory)
                item.BoughtThisVisit = false;
            var messages = new List<GameMessage>();

            foreach (var invProduct in inventory.ToList())
            {
                invProduct.TicksToExpire--;

                if (invProduct.TicksToExpire <= 0)
                {
                    switch (invProduct.Freshness)
                    {
                        case Freshness.Fresh:
                            invProduct.Freshness = Freshness.Normal;
                            invProduct.TicksToExpire = random.Next(1, 4);
                            break;

                        case Freshness.Normal:
                            invProduct.Freshness = Freshness.Expired;
                            invProduct.TicksToExpire = random.Next(1, 3);
                            messages.Add(new GameMessage("You have some old stuff in your inventory.", MessageType.Warning));
                            break;

                        case Freshness.Expired:
                            invProduct.Freshness = Freshness.Rotten;
                            toRemove.Add(invProduct);
                            messages.Add(new GameMessage($"Oh, no! Your {invProduct.Name} has been thrown away.", MessageType.Error));
                            break;
                    }
                }
            }

            foreach (var item in toRemove)
                inventory.Remove(item);

            return messages;
        }

        public List<MarketProduct> PrepareMarketOffer(int itemQuantity)
        {
            return productFactory.CreateMarketProducts(itemQuantity);
        }
    }
}
