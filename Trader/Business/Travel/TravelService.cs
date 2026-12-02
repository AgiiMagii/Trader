using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Trader.Business.Travel.Models;

namespace Trader.Business.Travel
{
    public class TravelService
    {
        private readonly TravelConfig config;

        public TravelService(TravelConfig config)
        {
            this.config = config;
            Validate();
        }

        public IReadOnlyList<string> CityNames => config.Cities.Select(c => c.Name).ToList();

        public bool Exists(string city)
        {
            return Find(city) != null;
        }

        public double GetDistance(string from, string to)
        {
            CityLocation a = Require(from);
            CityLocation b = Require(to);
            double dx = a.X - b.X;
            double dy = a.Y - b.Y;
            return Math.Round(Math.Sqrt(dx * dx + dy * dy));
        }

        public decimal GetTravelCost(string from, string to)
        {
            if (from == to)
                return 0m;

            decimal cost = Math.Round((decimal)GetDistance(from, to) * config.FuelCostPerDistance, 2);
            return Math.Max(cost, config.MinTravelCost);
        }

        public IReadOnlyList<string> GetUnlockedCities(decimal progress)
        {
            return config.Cities.Where(c => c.UnlockBalance <= progress).Select(c => c.Name).ToList();
        }

        public decimal GetUnlockBalance(string city)
        {
            return Require(city).UnlockBalance;
        }

        public bool IsUnlocked(string city, decimal progress)
        {
            CityLocation location = Find(city);
            return location != null && location.UnlockBalance <= progress;
        }

        public decimal GetCheapestTravelCost(string from, decimal progress = decimal.MaxValue)
        {
            var costs = config.Cities
                .Where(c => c.Name != from && c.UnlockBalance <= progress)
                .Select(c => GetTravelCost(from, c.Name)).ToList();
            return costs.Count == 0 ? 0m : costs.Min();
        }

        private CityLocation Find(string city)
        {
            return config.Cities.FirstOrDefault(c => c.Name == city);
        }

        private CityLocation Require(string city)
        {
            return Find(city) ?? throw new ArgumentException($"Unknown city '{city}'.", nameof(city));
        }

        private void Validate()
        {
            if (config == null || config.Cities == null || config.Cities.Count == 0)
                throw new InvalidDataException("The city list is empty.");
            if (config.Cities.Select(c => c.Name).Distinct().Count() != config.Cities.Count)
                throw new InvalidDataException("The city list contains duplicate names.");
            if (config.FuelCostPerDistance < 0 || config.MinTravelCost < 0)
                throw new InvalidDataException("Travel costs cannot be negative.");
        }
    }
}
