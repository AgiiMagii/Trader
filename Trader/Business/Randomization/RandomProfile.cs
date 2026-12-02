using System.Collections.Generic;

namespace Trader.Business.Randomization
{
    public class WeightedRange
    {
        public double Min { get; set; }
        public double Max { get; set; }
        public double Weight { get; set; } = 1;
    }

    public class RandomProfile
    {
        public List<WeightedRange> Ranges { get; set; } = new List<WeightedRange>();
    }
}
