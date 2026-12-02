using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Travel;
using Trader.Business.Travel.Models;

namespace Trader.Tests.Business
{
    [TestClass]
    public class TravelCheapestCostTests
    {
        [TestMethod]
        public void GetCheapestTravelCost_PicksNearestCity()
        {
            var service = new TravelService(new TravelConfig
            {
                FuelCostPerDistance = 1m,
                MinTravelCost = 0m,
                Cities = new List<CityLocation>
                {
                    new CityLocation { Name = "A", X = 0, Y = 0 },
                    new CityLocation { Name = "B", X = 10, Y = 0 },
                    new CityLocation { Name = "C", X = 100, Y = 0 }
                }
            });
            Assert.AreEqual(10m, service.GetCheapestTravelCost("A"));
            Assert.AreEqual(10m, service.GetCheapestTravelCost("B"));
            Assert.AreEqual(90m, service.GetCheapestTravelCost("C"));
        }
    }
}
