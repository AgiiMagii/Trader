using System;
using System.Collections.Generic;
using System.Linq;

namespace Trader.Business.Events
{
    public class EventService
    {
        private readonly Random random = new Random();

        public List<CityEvent> RollCityEvents(decimal balance)
        {
            double currentBalance = (double)balance;
            List<CityEvent> possibleEvents = CityEventLibrary.GetCityEvents();
            List<CityEvent> triggeredEvents = new List<CityEvent>();

            triggeredEvents.AddRange(
                possibleEvents
                    .Where(e => e.IsRegularEvent && currentBalance >= e.MinBalanceThreshold)
            );

            var irregularCandidates = possibleEvents
                .Where(e => !e.IsRegularEvent
                            && currentBalance >= e.MinBalanceThreshold
                            && random.NextDouble() <= e.Probability)
                .ToList();

            if (irregularCandidates.Count > 0)
            {
                var selected = irregularCandidates[random.Next(irregularCandidates.Count)];
                triggeredEvents.Add(selected);
            }

            return triggeredEvents;
        }
    }
}
