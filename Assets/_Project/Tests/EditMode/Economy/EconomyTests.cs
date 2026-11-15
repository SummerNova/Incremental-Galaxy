using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Stats;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Economy
{
    public sealed class EconomyTests
    {
        [TestCase(10d, 1.5d, 0, 10d)]
        [TestCase(10d, 1.5d, 1, 15d)]
        [TestCase(10d, 1.5d, 2, 23d)]
        [TestCase(10d, 1.5d, 5, 76d)]
        [TestCase(1234d, 1d, 0, 1200d)]
        [TestCase(0.4d, 2d, 0, 1d)]
        public void NodeCost_ForLevel_GrowsAndRoundsToTwoDigits(double baseCost, double growth, int level, double expected)
        {
            Assert.That(CostFormula.NodeCost(baseCost, growth, level), Is.EqualTo(expected).Within(1e-9));
        }

        [Test]
        public void NodeCost_AcrossLevels_NeverGetsCheaper()
        {
            double previous = 0d;
            for (int level = 0; level < 30; level++)
            {
                double cost = CostFormula.NodeCost(7d, 1.14d, level);
                Assert.That(cost, Is.GreaterThanOrEqualTo(previous));
                previous = cost;
            }
        }

        [Test]
        public void Wallet_TrySpend_TakesTheAmountOnlyWhenAffordable()
        {
            Wallet wallet = new Wallet(stardust: 50d);

            Assert.That(wallet.TrySpend(CurrencyType.Stardust, 60d), Is.False);
            Assert.That(wallet.Stardust, Is.EqualTo(50d));
            Assert.That(wallet.TrySpend(CurrencyType.Stardust, 20d), Is.True);
            Assert.That(wallet.Stardust, Is.EqualTo(30d));
            Assert.That(wallet.TrySpend(CurrencyType.Elements, 1d), Is.False);
        }

        [Test]
        public void Wallet_Add_IgnoresNegativeAndBrokenAmounts()
        {
            Wallet wallet = new Wallet(stardust: 5d);
            int changes = 0;
            wallet.Changed += () => changes++;

            wallet.Add(CurrencyType.Stardust, -3d);
            wallet.Add(CurrencyType.Stardust, double.NaN);
            wallet.Add(CurrencyType.Stardust, double.PositiveInfinity);
            wallet.Add(CurrencyType.Elements, 2d);

            Assert.That(wallet.Stardust, Is.EqualTo(5d));
            Assert.That(wallet.Elements, Is.EqualTo(2d));
            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void StatBlock_Get_AddsFirstThenMultiplies()
        {
            StatBlock block = new StatBlock();
            block.SetBase(StatId.GravityReach, 4f);

            block.Apply(new StatModifier(StatId.GravityReach, StatOp.Add, 1f), 2);
            block.Apply(new StatModifier(StatId.GravityReach, StatOp.Multiply, 0.25f), 2);
            block.Apply(new StatModifier(StatId.GravityReach, StatOp.Multiply, 1f));

            // (4 + 2) x (1 + 0.25 x 2) x (1 + 1) = 6 x 1.5 x 2.
            Assert.That(block.Get(StatId.GravityReach), Is.EqualTo(18f).Within(0.0001f));
        }

        [Test]
        public void StatBlock_Clone_DoesNotShareChanges()
        {
            StatBlock original = new StatBlock();
            original.SetBase(StatId.MoveSpeed, 5f);
            StatBlock copy = original.Clone();

            copy.Apply(new StatModifier(StatId.MoveSpeed, StatOp.Add, 3f));

            Assert.That(original.Get(StatId.MoveSpeed), Is.EqualTo(5f));
            Assert.That(copy.Get(StatId.MoveSpeed), Is.EqualTo(8f));
        }

        [Test]
        public void StatBlock_NegativeMultiplier_NeverGoesBelowZero()
        {
            StatBlock block = new StatBlock();
            block.SetBase(StatId.DashCooldown, 3f);

            block.Apply(new StatModifier(StatId.DashCooldown, StatOp.Multiply, -0.6f), 3);

            Assert.That(block.Get(StatId.DashCooldown), Is.EqualTo(0f));
        }
    }
}
