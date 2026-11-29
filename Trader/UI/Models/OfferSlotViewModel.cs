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
        public string QuantityText => $"x{Product.Quantity}";
        public string PriceText => $"{Product.Price:F2}\u20AC";

        public void Refresh()
        {
            OnPropertyChanged(nameof(QuantityText));
            OnPropertyChanged(nameof(PriceText));
        }
    }
}
