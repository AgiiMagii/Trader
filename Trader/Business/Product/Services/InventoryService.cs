using System;
using System.Collections.Generic;
using System.Linq;
using Trader.Lib;

namespace Trader.Business.Products
{
    public class InventoryService
    {
        private readonly Random random = new Random();

        public Product Find(List<Product> inventory, string productName)
        {
            return inventory.FirstOrDefault(p => p.Name == productName);
        }

        public Product FindForSale(List<Product> inventory, string productName)
        {
            return inventory
                .Where(p => p.Name == productName)
                .OrderBy(p => p.Freshness)
                .ThenBy(p => p.TicksToExpire)
                .FirstOrDefault();
        }

        public bool HasProducts(List<Product> inventory)
        {
            return inventory.Count > 0 && inventory.Any(item => item.Quantity > 0);
        }

        public void AddPurchased(List<Product> inventory, Product offer, int quantity)
        {
            Product existing = inventory.FirstOrDefault(p =>
                p.Name == offer.Name &&
                p.Freshness == offer.Freshness &&
                p.TicksToExpire == offer.TicksToExpire);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                inventory.Add(new Product(false)
                {
                    Name = offer.Name,
                    Quantity = quantity,
                    Freshness = offer.Freshness,
                    TicksToExpire = offer.TicksToExpire,
                    Type = offer.Type,
                });
            }
        }

        public void Remove(List<Product> inventory, Product product)
        {
            inventory.Remove(product);
        }

        public List<GameMessage> AgeProducts(List<Product> inventory, List<Product> toRemove)
        {
            toRemove.Clear();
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
    }
}
