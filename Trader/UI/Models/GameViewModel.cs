using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Trader.Business.Game;
using Trader.Engine;
using Trader.Engine.Models;
using Trader.UI.Messages;


namespace Trader.UI.Models
{
    public class GameViewModel : ObservableObject
    {
        private const int InventorySlotCount = 5;

        private readonly GameEngine engine;

        private decimal balance;
        private double bestScore;
        private string currentCity;
        private string selectedProductName = string.Empty;
        private int quantity;
        private decimal buyPrice;
        private decimal sellPrice;
        private string infoMessage = string.Empty;
        private bool isGameOver;

        public GameViewModel(GameEngine engine)
        {
            this.engine = engine;

            for (int i = 0; i < InventorySlotCount; i++)
                InventorySlots.Add(new InventorySlotViewModel());

            TravelCommand = new RelayCommand(p => Travel(p as string));
            SelectProductCommand = new RelayCommand(p => SelectProduct(p as OfferSlotViewModel));
            ChangeQuantityCommand = new RelayCommand(p => ChangeQuantity(Convert.ToInt32(p)));
            BuyCommand = new RelayCommand(_ => Buy());
            SellCommand = new RelayCommand(_ => Sell());
            SaveCommand = new RelayCommand(_ => Save());
            LoadGameCommand = new RelayCommand(_ => RequestSavedGames());
            BackToMainMenuCommand = new RelayCommand(_ => RequestMainMenu());
            StartOverCommand = new RelayCommand(_ => StartOver());
            BuyOfferCommand = new RelayCommand(p => QuickTrade(p as OfferSlotViewModel, true));
            SellItemCommand = new RelayCommand(p => QuickTrade(p as InventorySlotViewModel, false));
        }

        public event Action<GameMessage> MessageRaised;
        public event Action BackToMainMenuRequested;
        public event Action SavedGamesRequested;

        public ObservableCollection<OfferSlotViewModel> Offers { get; } = new ObservableCollection<OfferSlotViewModel>();
        public ObservableCollection<InventorySlotViewModel> InventorySlots { get; } = new ObservableCollection<InventorySlotViewModel>();

        public ObservableCollection<CityCardViewModel> Cities { get; } = new ObservableCollection<CityCardViewModel>();
        public ICommand BuyOfferCommand { get; }
        public ICommand SellItemCommand { get; }
        public ICommand TravelCommand { get; }
        public ICommand SelectProductCommand { get; }
        public ICommand ChangeQuantityCommand { get; }
        public ICommand BuyCommand { get; }
        public ICommand SellCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand LoadGameCommand { get; }
        public ICommand BackToMainMenuCommand { get; }
        public ICommand StartOverCommand { get; }

        public decimal Balance
        {
            get => balance;
            private set => SetProperty(ref balance, value);
        }

        public double BestScore
        {
            get => bestScore;
            private set => SetProperty(ref bestScore, value);
        }

        public string CurrentCity
        {
            get => currentCity;
            private set => SetProperty(ref currentCity, value);
        }

        public string SelectedProductName
        {
            get => selectedProductName;
            private set => SetProperty(ref selectedProductName, value);
        }

        public int Quantity
        {
            get => quantity;
            private set => SetProperty(ref quantity, value);
        }

        public decimal BuyPrice
        {
            get => buyPrice;
            private set => SetProperty(ref buyPrice, value);
        }

        public decimal SellPrice
        {
            get => sellPrice;
            private set => SetProperty(ref sellPrice, value);
        }

        public string InfoMessage
        {
            get => infoMessage;
            private set => SetProperty(ref infoMessage, value);
        }

        public bool IsGameOver
        {
            get => isGameOver;
            private set => SetProperty(ref isGameOver, value);
        }

        public void StartGame(GameState state, string saveFilePath)
        {
            engine.Start(state, saveFilePath);
            IsGameOver = false;
            SelectedProductName = string.Empty;
            Quantity = 0;
            InfoMessage = string.Empty;
            LoadFromEngine();
        }

        private void LoadFromEngine()
        {
            CurrentCity = engine.CurrentCity;
            BestScore = engine.BestScore;
            RefreshOffers(true);
            RefreshCities();
            RefreshInventory();
            RefreshBalance();
            RefreshPrices();
        }

        private void RefreshCities()
        {
            Cities.Clear();
            foreach (var city in engine.GetCities())
                Cities.Add(new CityCardViewModel(city));
        }

        private void QuickTrade(object card, bool buy)
        {
            string name = (card as OfferSlotViewModel)?.Name ?? (card as InventorySlotViewModel)?.Name;
            if (string.IsNullOrEmpty(name))
                return;

            SelectedProductName = name;
            if (Quantity <= 0)
                Quantity = 1;
            RefreshPrices();

            if (buy)
                Buy();
            else
                Sell();
        }

        private void RefreshOffers(bool enableAll)
        {
            Offers.Clear();
            foreach (var offer in engine.CityOffers)
                Offers.Add(new OfferSlotViewModel(offer, enableAll || offer.Quantity > 0));
        }

        private void RefreshInventory()
        {
            for (int i = 0; i < InventorySlots.Count; i++)
            {
                var item = i < engine.Inventory.Count ? engine.Inventory[i] : null;
                InventorySlots[i].SetProduct(item, item == null ? null : engine.GetUnitSellRevenue(item));
            }
        }

        private void RefreshBalance()
        {
            Balance = engine.Balance;
        }

        private void RefreshPrices()
        {
            BuyPrice = engine.GetBuyCost(SelectedProductName, Quantity);
            SellPrice = engine.GetSellRevenue(SelectedProductName, Quantity);
        }

        private void RaiseMessages(IEnumerable<GameMessage> messages)
        {
            foreach (var message in messages)
                MessageRaised?.Invoke(message);
        }

        private void Travel(string city)
        {
            if (string.IsNullOrEmpty(city))
                return;

            var messages = engine.Travel(city);

            CurrentCity = engine.CurrentCity;
            RefreshOffers(false);
            RefreshCities();
            RefreshInventory();
            RefreshBalance();

            InfoMessage = string.Empty;
            Quantity = 0;
            RefreshPrices();

            RaiseMessages(messages);
            IsGameOver = engine.IsGameOver();
        }

        private void SelectProduct(OfferSlotViewModel slot)
        {
            if (slot == null)
                return;

            SelectedProductName = slot.Name;
            RefreshPrices();
            InfoMessage = string.Empty;
        }

        private void ChangeQuantity(int delta)
        {
            if (engine.FindOffer(SelectedProductName) == null)
                return;

            if (delta > 0)
                Quantity++;
            else if (Quantity > 0)
                Quantity--;

            var evaluation = engine.EvaluateQuantity(SelectedProductName, Quantity);
            if (evaluation.Info != null)
                InfoMessage = evaluation.Info;
            if (evaluation.Message != null)
                MessageRaised?.Invoke(evaluation.Message);
            Quantity = evaluation.Quantity;

            RefreshPrices();
        }

        private void Buy()
        {
            var result = engine.Buy(SelectedProductName, Quantity);

            if (result.Success)
            {
                Offers.FirstOrDefault(o => o.Product == result.Offer)?.Refresh();
                Quantity = 0;
                SelectedProductName = string.Empty;
                RefreshPrices();
                RefreshBalance();
                RefreshInventory();
            }

            RaiseMessages(result.Messages);
        }

        private void Sell()
        {
            var result = engine.Sell(SelectedProductName, Quantity);

            if (result.Success)
            {
                Quantity = 0;
                SelectedProductName = string.Empty;
                InfoMessage = string.Empty;
                BestScore = engine.BestScore;
                RefreshPrices();
                RefreshBalance();
                RefreshInventory();
                IsGameOver = result.IsGameOver;
            }

            RaiseMessages(result.Messages);
        }

        private void Save()
        {
            try
            {
                engine.SaveGame();
                MessageRaised?.Invoke(new GameMessage("Game saved successfully.", MessageType.Info));
            }
            catch (Exception ex)
            {
                MessageRaised?.Invoke(new GameMessage($"Error saving game: {ex.Message}", MessageType.Error));
            }
        }

        private void RequestSavedGames()
        {
            IsGameOver = false;
            SavedGamesRequested?.Invoke();
        }

        private void RequestMainMenu()
        {
            BackToMainMenuRequested?.Invoke();
            IsGameOver = false;
        }

        private void StartOver()
        {
            IsGameOver = false;
            engine.StartOver();
            LoadFromEngine();
        }
    }
}
