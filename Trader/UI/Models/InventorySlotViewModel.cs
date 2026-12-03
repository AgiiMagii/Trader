using Trader.Business.Products;
using Trader.Business.Products.Models;

namespace Trader.UI.Models
{
    public class InventorySlotViewModel : ObservableObject
    {
        private InventoryProduct product;
        private decimal? unitRevenue;
        private int selectedQuantity;

        public int SelectedQuantity
        {
            get => selectedQuantity;
            set => SetProperty(ref selectedQuantity, value);
        }

        public int AvailableQuantity => product?.Quantity ?? 0;
        public bool CanSell => product != null && !product.BoughtThisVisit && unitRevenue.HasValue;

        public void SetProduct(InventoryProduct value, decimal? revenuePerUnit = null)
        {
            product = value;
            unitRevenue = revenuePerUnit;
            SelectedQuantity = product == null ? 0 : System.Math.Min(selectedQuantity, product.Quantity);
            OnPropertyChanged(nameof(CanSell));
            OnPropertyChanged(nameof(AvailableQuantity));
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(ImagePath));
            OnPropertyChanged(nameof(Text));
            OnPropertyChanged(nameof(ProfitText));
            OnPropertyChanged(nameof(IsProfit));
            OnPropertyChanged(nameof(IsLoss));
            OnPropertyChanged(nameof(HasProduct));
            OnPropertyChanged(nameof(ProductFreshness));
        }

        public string Name => product?.Name;
        public bool HasProduct => product != null;
        public bool IsProfit => product != null && unitRevenue.HasValue && unitRevenue.Value - product.PurchasePrice > 0;
        public bool IsLoss => product != null && unitRevenue.HasValue && unitRevenue.Value - product.PurchasePrice < 0;

        public string ProfitText
        {
            get
            {
                if (product == null)
                    return string.Empty;
                if (!unitRevenue.HasValue)
                    return "Not wanted here";

                decimal diff = unitRevenue.Value - product.PurchasePrice;
                return $"{(diff >= 0 ? "+" : "")}{diff:F2}\u20AC each";
            }
        }

        public string ImagePath => product?.ImagePath;
        public string Text => product == null ? string.Empty : $"{product.Name} x{product.Quantity}";
        public Freshness? ProductFreshness => product?.Freshness;
    }
}
