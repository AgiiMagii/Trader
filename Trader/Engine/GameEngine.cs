using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Trader.Business.Accountant;
using Trader.Business.Cities;
using Trader.Business.Events;
using Trader.Business.Game;
using Trader.Business.Players;
using Trader.Business.Pricing;
using Trader.Business.Products;
using Trader.Business.Products.Models;
using Trader.Business.Statistics;
using Trader.Business.Travel;
using Trader.Engine.Models;
using Trader.UI.Messages;

namespace Trader.Engine
{
    public class GameEngine
    {
        private const decimal GameOverBalanceThreshold = 10m;

        private readonly AccountService accountService;
        private readonly PricingService pricingService;
        private readonly CityService cityService;
        private readonly ProductService productService;
        private readonly EventService eventService;
        private readonly BestScoreService bestScoreService;
        private readonly GameService gameService;
        private readonly TravelService travelService;
        private readonly Player player = new Player();
        private Dictionary<string, CityMarket> markets = new Dictionary<string, CityMarket>();
        private CityMarket market = new CityMarket();

        public GameEngine(
            AccountService accountService,
            PricingService pricingService,
            CityService cityService,
            ProductService productService,
            EventService eventService,
            BestScoreService bestScoreService,
            GameService gameService,
            TravelService travelService)
        {
            this.travelService = travelService;
            this.accountService = accountService;
            this.pricingService = pricingService;
            this.cityService = cityService;
            this.productService = productService;
            this.eventService = eventService;
            this.bestScoreService = bestScoreService;
            this.gameService = gameService;
        }

        public decimal Balance => accountService.GetBalance();
        public decimal Progress => Math.Max(Balance, (decimal)player.BestScore);
        public double BestScore => player.BestScore;
        public string CurrentCity => player.CurrentCity;
        public IReadOnlyList<InventoryProduct> Inventory => player.Inventory;
        public IReadOnlyList<MarketProduct> CityOffers => market.Sells;
        public IReadOnlyList<MarketProduct> CityWants => market.Wants;
        public int OfferItemCount => 6;
        public int InventoryCapacity => 5;
        public int WantItemCount => 6;

        public decimal GetBalance()
        {
            return accountService.GetBalance();
        }

        public void Start(GameState state, string saveFilePath)
        {
            accountService.Reset((decimal)state.PlayerBalance);

            player.SaveFilePath = saveFilePath;
            player.GameName = Path.GetFileNameWithoutExtension(saveFilePath);
            player.CurrentCity = state.CurrentCity;
            player.BestScore = state.BestScore;
            player.Inventory = state.Inventory ?? new List<InventoryProduct>();
            player.ToRemove = state.ToRemove ?? new List<InventoryProduct>();

            markets = state.Markets ?? new Dictionary<string, CityMarket>();
            EnsureUnlockedMarkets();
            market = markets[player.CurrentCity];
        }

        private void EnsureUnlockedMarkets()
        {
            var cities = new List<string>(travelService.GetUnlockedCities(Progress));
            if (!cities.Contains(player.CurrentCity))
                cities.Add(player.CurrentCity);
            cityService.EnsureMarkets(markets, cities, OfferItemCount, WantItemCount, Progress);
        }

        public void StartOver()
        {
            Start(gameService.CreateNew(), player.SaveFilePath);
        }

        public void SaveGame()
        {
            GameState state = new GameState
            {
                PlayerBalance = (double)Balance,
                Inventory = player.Inventory,
                Markets = markets,
                ToRemove = player.ToRemove,
                CurrentCity = player.CurrentCity,
                BestScore = player.BestScore
            };
            gameService.Save(state, player.SaveFilePath);
        }

        public bool IsGameOver()
        {
            return (Balance < GameOverBalanceThreshold && !productService.HasProducts(player.Inventory)) || IsStranded();
        }

        private bool IsStranded()
        {
            if (accountService.CanAfford(travelService.GetCheapestTravelCost(player.CurrentCity, Progress)))
                return false;

            return !player.Inventory.Any(p =>
                p.Quantity > 0 &&
                p.Freshness != Freshness.Rotten &&
                cityService.GetRemainingDemand(market, p.Name) > 0);
        }

        public MarketProduct FindOffer(string productName)
        {
            return cityService.FindSell(market, productName);
        }

        public MarketProduct FindWant(string productName)
        {
            return cityService.FindWant(market, productName);
        }

        public IReadOnlyList<CityInfo> GetCities()
        {
            return travelService.CityNames.Select(name => new CityInfo
            {
                Name = name,
                IsCurrent = name == player.CurrentCity,
                IsUnlocked = travelService.IsUnlocked(name, Progress),
                UnlockBalance = travelService.GetUnlockBalance(name),
                TravelCost = travelService.GetTravelCost(player.CurrentCity, name),
                WantImages = name != player.CurrentCity && markets.ContainsKey(name) && travelService.IsUnlocked(name, Progress)
                    ? markets[name].Wants
                        .Where(w => w.MaxDemand > 0 && player.Inventory.Any(i => i.Name == w.Name && i.Quantity > 0))
                        .Select(w => w.ImagePath).Distinct().ToList()
                    : new List<string>()
            }).ToList();
        }

        public decimal? GetUnitSellRevenue(InventoryProduct product)
        {
            MarketProduct want = FindWant(product.Name);
            if (want == null || cityService.GetRemainingDemand(market, product.Name) <= 0)
                return null;

            return pricingService.CalculateDiscountedSellPrice(want.Price, product.Freshness, 1);
        }

        public List<GameMessage> Travel(string city)
        {
            var messages = new List<GameMessage>();

            if (!travelService.Exists(city))
            {
                messages.Add(new GameMessage($"Unknown destination {city}.", MessageType.Error));
                return messages;
            }

            if (city == player.CurrentCity)
            {
                messages.Add(new GameMessage($"You are already in {city}.", MessageType.Info));
                return messages;
            }

            if (!travelService.IsUnlocked(city, Progress))
            {
                messages.Add(new GameMessage($"{city} is still locked. Grow your wealth to unlock it.", MessageType.Warning));
                return messages;
            }

            decimal travelCost = travelService.GetTravelCost(player.CurrentCity, city);
            if (!accountService.CanAfford(travelCost))
            {
                messages.Add(new GameMessage($"You need {travelCost:F2}\u20AC to travel to {city}.", MessageType.Warning));
                return messages;
            }
            if (travelCost > 0)
            {
                accountService.Withdraw(travelCost);
                messages.Add(new GameMessage($"Travel to {city} cost {travelCost:F2}\u20AC.", MessageType.Info));
            }

            player.CurrentCity = city;
            EnsureUnlockedMarkets();
            market = markets[city];
            cityService.ReplenishExcept(markets, travelService.GetUnlockedCities(Progress), city, OfferItemCount, WantItemCount, Progress);

            messages.AddRange(productService.AgeProducts(player.Inventory, player.ToRemove));

            List<CityEvent> events = eventService.RollCityEvents(Balance);
            if (events.Count > 0)
            {
                foreach (var cityEvent in events)
                {
                    if (cityEvent.BalanceChange > 0)
                    {
                        accountService.Deposit((decimal)cityEvent.BalanceChange);
                        messages.Add(new GameMessage(cityEvent.Description, MessageType.Success));
                    }
                    else if (cityEvent.BalanceChange < 0)
                    {
                        accountService.Withdraw((decimal)(-cityEvent.BalanceChange));
                        messages.Add(new GameMessage(cityEvent.Description, MessageType.Error));
                    }
                }
            }
            else
            {
                messages.Add(new GameMessage($"You traveled to {city}.", MessageType.Info));
            }

            return messages;
        }

        public decimal GetBuyCost(string productName, int quantity)
        {
            MarketProduct offer = FindOffer(productName);
            return offer == null ? 0m : pricingService.CalculateBuyCost(offer.Price, quantity);
        }

        public decimal GetSellRevenue(string productName, int quantity)
        {
            if (quantity <= 0)
                return 0m;

            InventoryProduct invProduct = productService.Find(player.Inventory, productName);
            MarketProduct cityOffer = FindWant(productName);
            if (invProduct == null || cityOffer == null)
                return 0m;

            return pricingService.CalculateDiscountedSellPrice(cityOffer.Price, invProduct.Freshness, quantity);
        }

        public QuantityEvaluation EvaluateQuantity(InventoryProduct invProduct, int quantity)
        {
            var evaluation = new QuantityEvaluation { Quantity = quantity };
            if (invProduct == null)
                return evaluation;
            string productName = invProduct.Name;

            MarketProduct cityOffer = FindWant(productName);
            if (cityOffer == null)
                return evaluation;

            int maxSell = cityService.GetRemainingDemand(market, productName);

            if (maxSell <= 0)
            {
                if (quantity > 0)
                {
                    evaluation.Message = new GameMessage($"The city doesn't want any more {invProduct.Name}.", MessageType.Warning);
                }
            }
            else if (quantity < maxSell)
            {
                evaluation.Info = $"You can sell up to {maxSell} units of {invProduct.Name} to the city.";
            }
            else if (quantity == maxSell)
            {
                evaluation.Info = $"You are at the max amount the city wants {maxSell}.";
            }
            else
            {
                evaluation.Message = new GameMessage($"The city doesn't want more than {maxSell} units of {invProduct.Name}.", MessageType.Warning);
                evaluation.Quantity = maxSell;
            }

            return evaluation;
        }

        public TradeResult Buy(string productName, int quantity)
        {
            var result = new TradeResult();

            if (string.IsNullOrEmpty(productName))
            {
                result.Messages.Add(new GameMessage("Please select a valid product and quantity to buy.", MessageType.Error));
                return result;
            }

            MarketProduct selectedProduct = FindOffer(productName);
            if (selectedProduct == null)
            {
                result.Messages.Add(new GameMessage("Please select a product to buy.", MessageType.Error));
                return result;
            }
            if (quantity > selectedProduct.Quantity)
            {
                result.Messages.Add(new GameMessage($"Cannot buy more than {selectedProduct.Quantity} units of {selectedProduct.Name}.", MessageType.Warning));
                return result;
            }
            if (quantity <= 0)
            {
                result.Messages.Add(new GameMessage("Please enter a quantity you want to buy.", MessageType.Error));
                return result;
            }

            decimal totalCost = pricingService.CalculateBuyCost(selectedProduct.Price, quantity);
            if (!productService.CanAdd(player.Inventory, selectedProduct.Name, InventoryCapacity))
            {
                result.Messages.Add(new GameMessage("You have no room for new products.", MessageType.Warning));
                return result;
            }
            if (!accountService.CanAfford(totalCost))
            {
                result.Messages.Add(new GameMessage("Not enough money to complete the purchase.", MessageType.Warning));
                return result;
            }

            productService.AddPurchased(player.Inventory, selectedProduct, quantity);
            cityService.RegisterPurchase(selectedProduct, quantity);
            accountService.Withdraw(totalCost);

            result.Success = true;
            result.Offer = selectedProduct;
            result.Messages.Add(new GameMessage($"You bought {quantity} units of {selectedProduct.Name}, and spent {totalCost}\u20AC.", MessageType.Info));
            return result;
        }

        public TradeResult Sell(InventoryProduct invProduct, int quantity)
        {
            var result = new TradeResult();

            if (invProduct == null || !player.Inventory.Contains(invProduct) || invProduct.BoughtThisVisit)
            {
                result.Messages.Add(new GameMessage("Please select a product to sell.", MessageType.Error));
                return result;
            }
            string productName = invProduct.Name;
            if (quantity > invProduct.Quantity)
            {
                result.Messages.Add(new GameMessage($"Cannot sell more than {invProduct.Quantity} units of {invProduct.Name}.", MessageType.Warning));
                return result;
            }
            if (quantity <= 0)
            {
                result.Messages.Add(new GameMessage("Please enter a quantity you want to sell.", MessageType.Error));
                return result;
            }

            MarketProduct cityOffer = FindWant(productName);
            if (cityOffer == null)
            {
                result.Messages.Add(new GameMessage("The city doesn't want this product.", MessageType.Error));
                return result;
            }

            int remainingToSell = cityService.GetRemainingDemand(market, productName);
            if (remainingToSell <= 0)
            {
                result.Messages.Add(new GameMessage($"The city doesn't want any more {invProduct.Name}.", MessageType.Warning));
                return result;
            }

            int allowedToSell = Math.Min(quantity, remainingToSell);
            if (allowedToSell < quantity)
            {
                result.Messages.Add(new GameMessage(
                    $"The city only accepted {allowedToSell} units of {invProduct.Name}. " +
                    $"{quantity - allowedToSell} remain in your inventory.", MessageType.Warning));
            }

            invProduct.Quantity -= allowedToSell;
            cityService.RegisterSale(cityOffer, allowedToSell);

            decimal totalRevenue = pricingService.CalculateDiscountedSellPrice(cityOffer.Price, invProduct.Freshness, allowedToSell);
            accountService.Deposit(totalRevenue);

            if (invProduct.Quantity <= 0)
            {
                productService.Remove(player.Inventory, invProduct);
            }

            result.IsGameOver = IsGameOver();

            double score = (double)Balance;
            if (bestScoreService.IsNewBestScore(score, player.BestScore))
            {
                player.BestScore = score;
                result.Messages.Add(new GameMessage("New Best Score!", MessageType.Success));
            }
            bestScoreService.UpdateBestScore(player.GameName, score);

            result.Success = true;
            
            result.Messages.Add(new GameMessage($"You sold {allowedToSell} units of {invProduct.Name}, and earned {totalRevenue:F2}\u20AC.", MessageType.Info));
            return result;
        }
    }
}
