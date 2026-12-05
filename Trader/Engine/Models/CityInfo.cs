namespace Trader.Engine.Models
{
    public class CityInfo
    {
        public string Name { get; set; }
        public bool IsCurrent { get; set; }
        public bool IsUnlocked { get; set; }
        public decimal UnlockBalance { get; set; }
        public decimal TravelCost { get; set; }
        public System.Collections.Generic.List<string> WantImages { get; set; } = new System.Collections.Generic.List<string>();
    }
}
