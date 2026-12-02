using System.Collections.Generic;

namespace Trader.Business.Travel.Models
{
    public class CityLocation
    {
        public string Name { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public decimal UnlockBalance { get; set; }
    }

    public class TravelConfig
    {
        public decimal FuelCostPerDistance { get; set; }
        public decimal MinTravelCost { get; set; }
        public List<CityLocation> Cities { get; set; } = new List<CityLocation>();
    }
}
