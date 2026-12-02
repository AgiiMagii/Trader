namespace Trader.Business.Products.Models
{
    public class ProductConfig
    {
        public ProductType ProductType { get; set; }
        public ProductPriceCategory ProductPriceCategory { get; set; }
        public decimal UnlockBalance { get; set; }
    }
}
