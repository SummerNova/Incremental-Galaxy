using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Economy;
using IncrementalGalaxy.Core.Session;
using IncrementalGalaxy.Core.Settings;
using IncrementalGalaxy.Runtime.App;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Session
{
    public sealed class HubSummaryTests
    {
        private static readonly DateTime Created = new DateTime(2026, 11, 16, 0, 0, 0, DateTimeKind.Utc);

        [Test]
        public void Goal_BeforeTheLastStage_NamesTheNextStageToDiscover()
        {
            GameDefinition definition = TestGame.Create();
            Profile profile = new Profile(definition.Tree, Created) { BestStage = 0 };

            Assert.That(HubSummary.Goal(profile, definition), Is.EqualTo("Next discovery: Stage 1"));
            Assert.That(HubSummary.Title(profile, definition), Is.EqualTo("Stage 0"));
        }

        [Test]
        public void Goal_AtTheLastStage_NamesTheGalaxyTarget()
        {
            GameDefinition definition = TestGame.Create();
            Profile profile = new Profile(definition.Tree, Created) { BestStage = TestGame.StageCount - 1 };

            Assert.That(HubSummary.Goal(profile, definition), Is.EqualTo("Next goal: capture 3 bodies to form a galaxy"));
        }

        [Test]
        public void Goal_AfterWinning_SaysTheGalaxyIsFormed()
        {
            GameDefinition definition = TestGame.Create();
            Profile profile = new Profile(definition.Tree, Created) { BestStage = TestGame.StageCount - 1, HasWon = true };

            Assert.That(HubSummary.Goal(profile, definition), Does.StartWith("Galaxy formed."));
        }

        [Test]
        public void UpgradesReady_WithEnoughForOneNode_CountsOnlyWhatCanBeBought()
        {
            GameDefinition definition = TestGame.Create();
            Profile profile = new Profile(definition.Tree, Created);
            profile.Wallet.Add(CurrencyType.Stardust, 10d);

            // Only the root costs 10. Everything else is behind it or costs more.
            Assert.That(HubSummary.UpgradesReady(profile), Is.EqualTo(1));
        }

        [Test]
        public void Lines_ForANewSave_ShowTheWalletAndHowMuchOfTheTreeIsOwned()
        {
            GameDefinition definition = TestGame.Create();
            Profile profile = new Profile(definition.Tree, Created);
            profile.Wallet.Add(CurrencyType.Stardust, 1234d);

            List<KeyValuePair<string, string>> lines = HubSummary.Lines(profile, NumberNotation.Standard);

            Assert.That(lines[0], Is.EqualTo(new KeyValuePair<string, string>("Stardust", "1.23K")));
            Assert.That(lines.Find(line => line.Key == "Skill levels owned").Value, Is.EqualTo("0 / 8"));
        }
    }
}
