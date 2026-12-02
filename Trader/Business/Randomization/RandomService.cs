using System;
using System.Collections.Generic;

namespace Trader.Business.Randomization
{
    public class RandomService
    {
        private readonly Random random;

        public RandomService()
        {
            random = new Random();
        }

        public RandomService(int seed)
        {
            random = new Random(seed);
        }

        public int Next(int minInclusive, int maxExclusive)
        {
            return random.Next(minInclusive, maxExclusive);
        }

        public double NextDouble()
        {
            return random.NextDouble();
        }

        public T PickWeighted<T>(IReadOnlyList<T> items, Func<T, double> weightSelector)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("Items must contain at least one element.", nameof(items));

            double total = 0;
            foreach (T item in items)
            {
                double weight = weightSelector(item);
                if (double.IsNaN(weight) || double.IsInfinity(weight) || weight < 0)
                    throw new ArgumentException("Weights must be finite and not negative.", nameof(weightSelector));
                total += weight;
            }

            if (total <= 0)
                throw new ArgumentException("At least one weight must be greater than zero.", nameof(weightSelector));

            double roll = random.NextDouble() * total;
            double cumulative = 0;
            T lastPositive = default(T);
            foreach (T item in items)
            {
                double weight = weightSelector(item);
                if (weight <= 0)
                    continue;

                cumulative += weight;
                lastPositive = item;
                if (roll < cumulative)
                    return item;
            }

            return lastPositive;
        }

        public double NextDouble(RandomProfile profile)
        {
            WeightedRange range = PickRange(profile);
            return range.Min + random.NextDouble() * (range.Max - range.Min);
        }

        // Min and Max of the picked range are both inclusive.
        public int NextInt(RandomProfile profile)
        {
            WeightedRange range = PickRange(profile);
            return random.Next((int)range.Min, (int)range.Max + 1);
        }

        private WeightedRange PickRange(RandomProfile profile)
        {
            if (profile == null || profile.Ranges == null || profile.Ranges.Count == 0)
                throw new ArgumentException("Profile must contain at least one range.", nameof(profile));

            foreach (WeightedRange range in profile.Ranges)
            {
                if (range.Min > range.Max)
                    throw new ArgumentException("A range minimum cannot be greater than its maximum.", nameof(profile));
            }

            return PickWeighted(profile.Ranges, r => r.Weight);
        }
    }
}
