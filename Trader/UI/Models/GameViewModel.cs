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
        private readonly GameEngine engine;

        private decimal balance;
        private double bestScore;
        private string currentCity;
        private string infoMessage = string.Empty;
        private bool isGameOver;

        public GameViewModel(GameEngine engine)
        {
            this.engine = engine;

            for (int i = 0; i < engine.InventoryCapacity; i++)
                InventorySlots.Add(new InventorySlotViewModel());

            TravelCommand = new RelayCommand(p => Travel(p as string));
            SelectProductCommand = new RelayCommand(p => SelectProduct(p as OfferSlotViewModel));
            SaveCommand = new RelayCommand(_ => Save());
            LoadGameCommand = new RelayCommand(_ => RequestSavedGames());
            BackToMainMenuCommand = new RelayCommand(_ => RequestMainMenu());
            StartOverCommand = new RelayCommand(_ => StartOver());
            IncreaseOfferCommand = new RelayCommand(p => ChangeOfferQuantity(p as OfferSlotViewModel, 1));
            DecreaseOfferCommand = new RelayCommand(p => ChangeOfferQuantity(p as OfferSlotViewModel, -1));
            BuyOfferCommand = new RelayCommand(p => BuyOffer(p as OfferSlotViewModel));
            SellItemCommand = new RelayCommand(p => SellInventory(p as InventorySlotViewModel));
            IncreaseItemCommand = new RelayCommand(p => ChangeInventoryQuantity(p as InventorySlotViewModel, 1));
            DecreaseItemCommand = new RelayCommand(p => ChangeInventoryQuantity(p as InventorySlotViewModel, -1));
        }

        public event Action<GameMessage> MessageRaised;
        public event Action BackToMainMenuRequested;
        public event Action SavedGamesRequested;

        public ObservableCollection<OfferSlotViewModel> Offers { get; } = new ObservableCollection<OfferSlotViewModel>();
        public ObservableCollection<InventorySlotViewModel> InventorySlots { get; } = new ObservableCollection<InventorySlotViewModel>();

        public ObservableCollection<CityCardViewModel> Cities { get; } = new ObservableCollection<CityCardViewModel>();
        public ICommand IncreaseItemCommand { get; }
        public ICommand DecreaseItemCommand { get; }
        public ICommand IncreaseOfferCommand { get; }
        public ICommand DecreaseOfferCommand { get; }
        public ICommand BuyOfferCommand { get; }
        public ICommand SellItemCommand { get; }
        public ICommand TravelCommand { get; }
        public ICommand SelectProductCommand { get; }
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
        }

        private void RefreshCities()
        {
            Cities.Clear();
            foreach (var city in engine.GetCities())
                Cities.Add(new CityCardViewModel(city));
        }

        private void BuyOffer(OfferSlotViewModel slot)
        {
            if (slot == null || !slot.IsEnabled)
                return;

            SelectOffer(slot);
            int qty = slot.SelectedQuantity > 0 ? slot.SelectedQuantity : 1;
            var result = engine.Buy(slot.Name, qty);
            InfoMessage = string.Empty;

            if (result.Success)
            {
                slot.Refresh();
                slot.SelectedQuantity = 0;
                RefreshBalance();
                RefreshInventory();
            }

            RaiseMessages(result.Messages);
        }

        private void SellInventory(InventorySlotViewModel slot)
        {
            if (slot == null || !slot.CanSell)
                return;

            int qty = slot.SelectedQuantity > 0 ? slot.SelectedQuantity : 1;
            var result = engine.Sell(slot.Name, qty);
            InfoMessage = string.Empty;

            if (result.Success)
            {
                slot.SelectedQuantity = 0;
                BestScore = engine.BestScore;
                RefreshBalance();
                RefreshInventory();
                IsGameOver = result.IsGameOver;
            }

            RaiseMessages(result.Messages);
        }

        private void ChangeInventoryQuantity(InventorySlotViewModel slot, int delta)
        {
            if (slot == null || !slot.CanSell)
                return;

            int target = Math.Max(0, Math.Min(slot.SelectedQuantity + delta, slot.AvailableQuantity));
            if (delta > 0)
            {
                var evaluation = engine.EvaluateQuantity(slot.Name, target);
                if (evaluation.Message != null)
                    MessageRaised?.Invoke(evaluation.Message);
                if (evaluation.Info != null)
                    InfoMessage = evaluation.Info;
                target = evaluation.Quantity;
            }

            slot.SelectedQuantity = target;
        }

        private void SelectOffer(OfferSlotViewModel slot)
        {
            foreach (var offer in Offers)
                offer.IsSelected = offer == slot;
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

            RaiseMessages(messages);
            IsGameOver = engine.IsGameOver();
        }

        private void SelectProduct(OfferSlotViewModel slot)
        {
            if (slot == null || !slot.IsEnabled)
                return;

            SelectOffer(slot);
            InfoMessage = string.Empty;
        }

        private void ChangeOfferQuantity(OfferSlotViewModel slot, int delta)
        {
            if (slot == null || !slot.IsEnabled)
                return;

            SelectOffer(slot);
            int max = slot.Product.Quantity;
            if (slot.Product.Price > 0)
                max = Math.Min(max, (int)(engine.Balance / slot.Product.Price));

            slot.SelectedQuantity = Math.Max(0, Math.Min(slot.SelectedQuantity + delta, max));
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
