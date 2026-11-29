using System;
using System.Collections.Generic;
using System.IO;
using Trader.Business.Accountant;
using Trader.Business.Cities;
using Trader.Business.Events;
using Trader.Business.Game;
using Trader.Business.Players;
using Trader.Business.Pricing;
using Trader.Business.Products;
using Trader.Business.Statistics;
using Trader.Engine.Models;
using Trader.Lib;

namespace Trader.Engine
{
    public class GameEngine
    {
        private const decimal GameOverBalanceThreshold = 10m;

        private readonly AccountService accountService;
        private readonly PricingService pricingService;
        private readonly CityService cityService;
        private readonly InventoryService inventoryService;
        private readonly EventService eventService;
        private readonly BestScoreService bestScoreService;
        private readonly GameService gameService;
        private readonly Player player = new Player();
        private List<Product> cityOffers = new List<Product>();

        public GameEngine(
            AccountService accountService,
            PricingService pricingService,
            CityService cityService,
            InventoryService inventoryService,
            EventService eventService,
            BestScoreService bestScoreService,
            GameService gameService)
        {
            this.accountService = accountService;
            this.pricingService = pricingService;
            this.cityService = cityService;
            this.inventoryService = inventoryService;
            this.eventService = eventService;
            this.bestScoreService = bestScoreService;
            this.gameService = gameService;
        }

        public decimal Balance => accountService.GetBalance();
        public double BestScore => player.BestScore;
        public string CurrentCity => player.CurrentCity;
        public IReadOnlyList<Product> CityOffers => cityOffers;
        public IReadOnlyList<Product> Inventory => player.Inventory;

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
            player.Inventory = state.Inventory ?? new List<Product>();
            player.ToRemove = state.ToRemove ?? new List<Product>();

            cityOffers = state.CityOffers ?? new List<Product>();
            cityService.FillOffers(cityOffers);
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
                CityOffers = cityOffers,
                ToRemove = player.ToRemove,
                CurrentCity = player.CurrentCity,
                BestScore = player.BestScore
            };
            gameService.Save(state, player.SaveFilePath);
        }

        public bool IsGameOver()
        {
            return Balance < GameOverBalanceThreshold && !inventoryService.HasProducts(player.Inventory);
        }

        public Product FindOffer(string productName)
        {
            return cityService.FindOffer(cityOffers, productName);
        }

        public List<GameMessage> Travel(string city)
        {
            var messages = new List<GameMessage>();

            player.CurrentCity = city;
            cityOffers.Clear();
            cityService.FillOffers(cityOffers);

            messages.AddRange(inventoryService.AgeProducts(player.Inventory, player.ToRemove));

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
            Product offer = FindOffer(productName);
            return offer == null ? 0m : pricingService.CalculateBuyCost(offer.Price, quantity);
        }

        public decimal GetSellRevenue(string productName, int quantity)
        {
            if (quantity <= 0)
                return 0m;

            Product invProduct = inventoryService.Find(player.Inventory, productName);
            Product cityOffer = FindOffer(productName);
            if (invProduct == null || cityOffer == null)
                return 0m;

            return pricingService.CalculateDiscountedSellPrice(cityOffer.Price, invProduct.Freshness, quantity);
        }

        public QuantityEvaluation EvaluateQuantity(string productName, int quantity)
        {
            var evaluation = new QuantityEvaluation { Quantity = quantity };

            Product cityOffer = FindOffer(productName);
            Product invProduct = inventoryService.Find(player.Inventory, productName);
            if (cityOffer == null || invProduct == null)
                return evaluation;

            int maxSell = cityService.GetRemainingDemand(cityOffer);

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

            Product selectedProduct = FindOffer(productName);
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
            if (!accountService.CanAfford(totalCost))
            {
                result.Messages.Add(new GameMessage("Not enough money to complete the purchase.", MessageType.Warning));
                return result;
            }

            inventoryService.AddPurchased(player.Inventory, selectedProduct, quantity);
            cityService.RegisterPurchase(selectedProduct, quantity);
            accountService.Withdraw(totalCost);

            result.Success = true;
            result.Offer = selectedProduct;
            result.Messages.Add(new GameMessage($"You bought {quantity} units of {selectedProduct.Name}, and spent {totalCost}\u20AC.", MessageType.Info));
            return result;
        }

        public TradeResult Sell(string productName, int quantity)
        {
            var result = new TradeResult();

            if (string.IsNullOrEmpty(productName))
            {
                result.Messages.Add(new GameMessage("Please select a valid product and quantity to sell.", MessageType.Error));
                return result;
            }

            Product invProduct = inventoryService.FindForSale(player.Inventory, productName);
            if (invProduct == null)
            {
                result.Messages.Add(new GameMessage("Please select a product to sell.", MessageType.Error));
                return result;
            }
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

            Product cityOffer = FindOffer(productName);
            if (cityOffer == null)
            {
                result.Messages.Add(new GameMessage("No current city offer for this product.", MessageType.Error));
                return result;
            }

            int remainingToSell = cityService.GetRemainingDemand(cityOffer);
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
                inventoryService.Remove(player.Inventory, invProduct);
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
