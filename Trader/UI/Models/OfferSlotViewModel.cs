using Trader.Business.Products;

namespace Trader.UI.Models
{
    public class OfferSlotViewModel : ObservableObject
    {
        public OfferSlotViewModel(Product product, bool isEnabled)
        {
            Product = product;
            IsEnabled = isEnabled;
        }

        public Product Product { get; }
        public bool IsEnabled { get; }
        public string Name => Product.Name;
        public string ImagePath => Product.ImagePath;
        private int selectedQuantity;
        private bool isSelected;

        public int SelectedQuantity
        {
            get => selectedQuantity;
            set
            {
                if (SetProperty(ref selectedQuantity, value))
                    OnPropertyChanged(nameof(BuyText));
            }
        }

        public bool IsSelected
        {
            get => isSelected;
            set => SetProperty(ref isSelected, value);
        }

        public string BuyText => selectedQuantity > 0 ? "Buy" : "Buy All";
        public string QuantityText => $"{Product.Quantity} pcs";
        public string PriceText => $"{Product.Price:F2}\u20AC";

        public void Refresh()
        {
            OnPropertyChanged(nameof(QuantityText));
            OnPropertyChanged(nameof(PriceText));
        }
    }
}
