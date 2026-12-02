using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Travel;
using Trader.Business.Travel.Models;

namespace Trader.Tests.Business
{
    [TestClass]
    public class TravelServiceTests
    {
        private static TravelService Create()
        {
            return new TravelService(new TravelConfig
            {
                FuelCostPerDistance = 0.1m,
                MinTravelCost = 2m,
                Cities = new List<CityLocation>
                {
                    new CityLocation { Name = "A", X = 0, Y = 0 },
                    new CityLocation { Name = "B", X = 30, Y = 40 },
                    new CityLocation { Name = "C", X = 3, Y = 4 }
                }
            });
        }

        [TestMethod]
        public void GetDistance_UsesEuclideanDistance()
        {
            Assert.AreEqual(50d, Create().GetDistance("A", "B"));
        }

        [TestMethod]
        public void GetTravelCost_ScalesWithDistance()
        {
            Assert.AreEqual(5m, Create().GetTravelCost("A", "B"));
        }

        [TestMethod]
        public void GetTravelCost_AppliesMinimum()
        {
            Assert.AreEqual(2m, Create().GetTravelCost("A", "C"));
        }

        [TestMethod]
        public void GetTravelCost_SameCityIsFree()
        {
            Assert.AreEqual(0m, Create().GetTravelCost("A", "A"));
        }

        [TestMethod]
        [ExpectedException(typeof(System.IO.InvalidDataException))]
        public void Constructor_DuplicateCities_Throws()
        {
            new TravelService(new TravelConfig
            {
                Cities = new List<CityLocation> { new CityLocation { Name = "A" }, new CityLocation { Name = "A" } }
            });
        }
    }
}
