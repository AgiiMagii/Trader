using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Randomization;
using Trader.Infrastructure;

namespace Trader.Tests.Infrastructure
{
    [TestClass]
    public class ConfigLoaderTests
    {
        private readonly ConfigLoader loader = new ConfigLoader();

        [TestMethod]
        public void Parse_ReadsValidJson()
        {
            string json = "{ \"Ranges\": [ { \"Min\": 1, \"Max\": 4, \"Weight\": 2.5 } ] }";

            RandomProfile profile = loader.Parse<RandomProfile>(json, "test.json");

            Assert.AreEqual(1, profile.Ranges.Count);
            Assert.AreEqual(4, profile.Ranges[0].Max);
            Assert.AreEqual(2.5, profile.Ranges[0].Weight);
        }

        [TestMethod]
        public void Parse_InvalidJsonThrowsWithSourceName()
        {
            var ex = Assert.ThrowsException<InvalidDataException>(
                () => loader.Parse<RandomProfile>("{ not json", "broken.json"));

            StringAssert.Contains(ex.Message, "broken.json");
        }

        [TestMethod]
        public void Parse_EmptyContentThrows()
        {
            Assert.ThrowsException<InvalidDataException>(() => loader.Parse<RandomProfile>("null", "empty.json"));
        }

        [TestMethod]
        public void Load_MissingFileThrows()
        {
            Assert.ThrowsException<FileNotFoundException>(() => loader.Load<RandomProfile>("does-not-exist.json"));
        }
    }
}
