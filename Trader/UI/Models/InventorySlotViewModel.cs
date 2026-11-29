using Trader.Business.Products;

namespace Trader.UI.Models
{
    public class InventorySlotViewModel : ObservableObject
    {
        private Product product;

        public void SetProduct(Product value)
        {
            product = value;
            OnPropertyChanged(nameof(ImagePath));
            OnPropertyChanged(nameof(Text));
            OnPropertyChanged(nameof(ProductFreshness));
        }

        public string ImagePath => product?.ImagePath;
        public string Text => product == null ? string.Empty : $"{product.Name} x{product.Quantity}";
        public Freshness? ProductFreshness => product?.Freshness;
    }
}
