using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Trader.Business.Randomization;

namespace Trader.Tests.Business
{
    [TestClass]
    public class RandomServiceTests
    {
        private static readonly string[] Items = { "A", "B" };

        [TestMethod]
        public void PickWeighted_SameSeedGivesSameSequence()
        {
            var first = new RandomService(7);
            var second = new RandomService(7);

            for (int i = 0; i < 20; i++)
                Assert.AreEqual(first.PickWeighted(Items, x => 1), second.PickWeighted(Items, x => 1));
        }

        [TestMethod]
        public void PickWeighted_FollowsWeights()
        {
            var service = new RandomService(42);
            int b = 0;
            const int rolls = 10000;

            for (int i = 0; i < rolls; i++)
            {
                if (service.PickWeighted(Items, x => x == "A" ? 1 : 3) == "B")
                    b++;
            }

            double share = (double)b / rolls;
            Assert.IsTrue(share > 0.72 && share < 0.78, $"B share was {share}");
        }

        [TestMethod]
        public void PickWeighted_NeverPicksZeroWeight()
        {
            var service = new RandomService(1);
            for (int i = 0; i < 1000; i++)
                Assert.AreEqual("B", service.PickWeighted(Items, x => x == "A" ? 0 : 1));
        }

        [TestMethod]
        public void PickWeighted_RejectsInvalidInput()
        {
            var service = new RandomService(1);
            Assert.ThrowsException<ArgumentException>(() => service.PickWeighted(new string[0], x => 1));
            Assert.ThrowsException<ArgumentException>(() => service.PickWeighted(Items, x => -1));
            Assert.ThrowsException<ArgumentException>(() => service.PickWeighted(Items, x => 0));
            Assert.ThrowsException<ArgumentException>(() => service.PickWeighted(Items, x => double.NaN));
        }

        [TestMethod]
        public void NextInt_StaysInsideProfileRangesInclusive()
        {
            var service = new RandomService(3);
            var profile = new RandomProfile
            {
                Ranges = new List<WeightedRange>
                {
                    new WeightedRange { Min = 1, Max = 3, Weight = 5 },
                    new WeightedRange { Min = 8, Max = 9, Weight = 1 }
                }
            };

            var seen = new HashSet<int>();
            for (int i = 0; i < 2000; i++)
            {
                int value = service.NextInt(profile);
                Assert.IsTrue((value >= 1 && value <= 3) || (value >= 8 && value <= 9), $"Unexpected {value}");
                seen.Add(value);
            }

            Assert.IsTrue(seen.Contains(3) && seen.Contains(9));
        }

        [TestMethod]
        public void NextDouble_StaysInsideProfileRange()
        {
            var service = new RandomService(5);
            var profile = new RandomProfile
            {
                Ranges = new List<WeightedRange> { new WeightedRange { Min = 10, Max = 20 } }
            };

            for (int i = 0; i < 1000; i++)
            {
                double value = service.NextDouble(profile);
                Assert.IsTrue(value >= 10 && value <= 20);
            }
        }

        [TestMethod]
        public void Profile_RejectsEmptyOrInvertedRanges()
        {
            var service = new RandomService(1);
            Assert.ThrowsException<ArgumentException>(() => service.NextInt(new RandomProfile()));

            var inverted = new RandomProfile
            {
                Ranges = new List<WeightedRange> { new WeightedRange { Min = 5, Max = 1 } }
            };
            Assert.ThrowsException<ArgumentException>(() => service.NextInt(inverted));
        }
    }
}
