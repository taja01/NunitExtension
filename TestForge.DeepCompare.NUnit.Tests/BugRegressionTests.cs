using DeepCompare.NUnitExtension;
using NUnit.Framework;

namespace TestForge.DeepCompare.NUnit.Tests
{
    [TestFixture]
    public class BugRegressionTests
    {
        [Test]
        public void HashSetWithDifferentElements_IsDifferent()
        {
            var expected = new HashSet<int> { 1, 2 };
            var actual = new HashSet<int> { 3, 4 };

            var ex = Assert.Throws<AssertionException>(() => Assert.That(actual, Matches.DeeplyWith(expected)));

            Assert.That(ex!.Message, Does.Contain("[").Or.Contain("Count"));
        }

        [Test]
        public void HashSetWithSameElementsInDifferentInsertionOrder_IsEqual()
        {
            var expected = new HashSet<int> { 1, 2, 3 };
            var actual = new HashSet<int> { 3, 1, 2 };

            Assert.DoesNotThrow(() => Assert.That(actual, Matches.DeeplyWith(expected)));
        }

        [Test]
        public void IReadOnlyCollectionWithDifferentElements_IsDifferent()
        {
            IReadOnlyCollection<int> expected = new[] { 1, 2 };
            IReadOnlyCollection<int> actual = new[] { 3, 4 };

            var ex = Assert.Throws<AssertionException>(() => Assert.That(actual, Matches.DeeplyWith(expected)));

            Assert.That(ex!.Message, Does.Contain("Differences found"));
        }

        [Test]
        public void TimeSpanTolerance_IsAbsolute()
        {
            var expected = new TimeHolder { Value = TimeSpan.FromSeconds(-10) };
            var actual = new TimeHolder { Value = TimeSpan.FromSeconds(10) };

            var ex = Assert.Throws<AssertionException>(() =>
                Assert.That(actual, Matches.DeeplyWith(expected)
                    .WithGlobalDateTimeTolerance(TimeSpan.FromSeconds(5))));

            Assert.That(ex!.Message, Does.Contain("Value"));
        }

        [Test]
        public void NegativeTolerance_IsRejected()
        {
            var value = new TimeHolder { Value = TimeSpan.Zero };

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                Matches.DeeplyWith(value)
                    .WithGlobalDateTimeTolerance(TimeSpan.FromSeconds(-1)));
        }

        [Test]
        public void IndexerProperty_DoesNotThrow()
        {
            var expected = new IndexedValue { [0] = 1 };
            var actual = new IndexedValue { [0] = 2 };

            Assert.DoesNotThrow(() => Assert.That(actual, Matches.DeeplyWith(expected)));
        }

        [Test]
        public void WriteOnlyProperty_IsIgnored()
        {
            var expected = new WriteOnlyValue { Value = 1 };
            var actual = new WriteOnlyValue { Value = 2 };

            Assert.DoesNotThrow(() => Assert.That(actual, Matches.DeeplyWith(expected)));
        }

        [Test]
        public void CollectionCount_IsAlwaysCompared()
        {
            var expected = new List<int> { 1, 2, 3 };
            var actual = new List<int> { 1, 2 };

            var ex = Assert.Throws<AssertionException>(() =>
                Assert.That(actual, Matches.DeeplyWith(expected)));

            Assert.That(ex!.Message, Does.Contain("Count"));
        }

        [Test]
        public void CollectionElement_IsAlwaysCompared()
        {
            var expected = new List<int> { 1, 999 };
            var actual = new List<int> { 1, 2 };

            var ex = Assert.Throws<AssertionException>(() =>
                Assert.That(actual, Matches.DeeplyWith(expected)));

            Assert.That(ex!.Message, Does.Contain("[1]").Or.Contain("Differences found"));
        }

        [Test]
        public void MaxDifferencesWithExactLimit_DoesNotClaimTruncation()
        {
            var expected = Enumerable.Range(0, 3).ToList();
            var actual = expected.Select(x => x + 1).ToList();

            var ex = Assert.Throws<AssertionException>(() =>
                Assert.That(actual, Matches.DeeplyWith(expected).WithOptions(o => o.WithMaxDifferences(3))));

            Assert.That(ex!.Message, Does.Not.Contain("Maximum limit"));
        }

        private class TimeHolder
        {
            public TimeSpan Value { get; set; }
        }

        private class IndexedValue
        {
            public int this[int index]
            {
                get => 1;
                set { }
            }
        }

        private class WriteOnlyValue
        {
            private int _value;

            public int Value
            {
                set => _value = value;
            }
        }
    }
}
