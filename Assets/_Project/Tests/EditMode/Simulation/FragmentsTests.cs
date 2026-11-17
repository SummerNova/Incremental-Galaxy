using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;
using IncrementalGalaxy.Core.Simulation;
using IncrementalGalaxy.Core.Simulation.Events;
using IncrementalGalaxy.Core.Simulation.Systems;
using IncrementalGalaxy.Tests.EditMode.Support;
using NUnit.Framework;

namespace IncrementalGalaxy.Tests.EditMode.Simulation
{
    /// <summary>
    /// The pieces a break makes (ADR 0014): one big piece and a spray of smaller ones, the
    /// smaller the faster, and none too big to absorb.
    /// </summary>
    public sealed class FragmentsTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void ChipAtImpact_FifthOfABody_LeavesAsAFallingSeriesOfPieces()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int body = TestGame.AddBody(run, 10f, 0f, 1f);
            float falloff = run.Definition.Tuning.FragmentSizeFalloff;

            Fragments.ChipAtImpact(run.Context, body, 0.2f, run.Bodies.Positions[body] - Vec2.Right, Vec2.Right, 5f);

            List<float> areas = PieceAreas(run, body);
            float total = 0f;
            foreach (float area in areas)
            {
                total += area;
            }

            Assert.That(areas.Count, Is.EqualTo(4));
            Assert.That(total, Is.EqualTo(0.2f).Within(Tolerance), "Everything that broke off is there to collect.");
            for (int k = 1; k < areas.Count; k++)
            {
                Assert.That(areas[k] / areas[k - 1], Is.EqualTo(falloff).Within(Tolerance), "Each piece is that share of the one before.");
            }

            Assert.That(run.Bodies.Radii[body], Is.EqualTo(MathF.Sqrt(0.8f)).Within(Tolerance));
        }

        [Test]
        public void ChipAtImpact_SmallestPiece_LeavesAtLeastTwiceAsFastAsTheBiggest()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int body = TestGame.AddBody(run, 10f, 0f, 1f);

            Fragments.ChipAtImpact(run.Context, body, 0.2f, run.Bodies.Positions[body] - Vec2.Right, Vec2.Right, 5f);

            int biggest = -1;
            int smallest = -1;
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (i == body)
                {
                    continue;
                }

                biggest = biggest < 0 || run.Bodies.Radii[i] > run.Bodies.Radii[biggest] ? i : biggest;
                smallest = smallest < 0 || run.Bodies.Radii[i] < run.Bodies.Radii[smallest] ? i : smallest;
            }

            Assert.That(run.Bodies.Velocities[smallest].Length, Is.GreaterThan(run.Bodies.Velocities[biggest].Length * 2f));
        }

        [Test]
        public void ChipAtImpact_BigBreak_MakesMorePiecesThatCarryAllOfItAndNoneTooBigToAbsorb()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int body = TestGame.AddBody(run, 10f, 0f, 2f);

            // Half of a body of area 4. Four pieces of that would be far past the absorb limit of 0.6.
            Fragments.ChipAtImpact(run.Context, body, 0.5f, run.Bodies.Positions[body] - (Vec2.Right * 2f), Vec2.Right, 5f);

            // Seven pieces of the biggest size could carry it, and the spray adds three.
            List<float> areas = PieceAreas(run, body);
            float total = 0f;
            for (int k = 0; k < areas.Count; k++)
            {
                total += areas[k];
                Assert.That(MathF.Sqrt(areas[k]), Is.LessThanOrEqualTo(run.Stats.AbsorbRatio));
                if (k > 0)
                {
                    Assert.That(areas[k], Is.LessThan(areas[k - 1]), "The sizes still fall, only more slowly.");
                }
            }

            Assert.That(areas.Count, Is.EqualTo(10));
            Assert.That(total, Is.EqualTo(2f).Within(0.005f), "Nothing of a big break is lost.");
        }

        [Test]
        public void ChipAtImpact_EnormousBreak_MakesTheMostPiecesAllOfTheBiggestSize()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int body = TestGame.AddBody(run, 10f, 0f, 4f);
            float biggest = run.Stats.AbsorbRatio * 0.9f;

            // Half of a body of area 16 is more than twelve pieces can carry.
            Fragments.ChipAtImpact(run.Context, body, 0.5f, run.Bodies.Positions[body] - (Vec2.Right * 4f), Vec2.Right, 5f);

            List<float> areas = PieceAreas(run, body);
            Assert.That(areas.Count, Is.EqualTo(12));
            foreach (float area in areas)
            {
                Assert.That(MathF.Sqrt(area), Is.EqualTo(biggest).Within(Tolerance));
            }
        }

        [Test]
        public void ChipAtImpact_Crumb_MakesFewerPiecesSoThatNoneIsTooSmallToExist()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int body = TestGame.AddBody(run, 10f, 0f, 1f);
            float smallest = run.Definition.Tuning.MinBodyRadius;

            // 0.004 in four pieces would leave the last of them at a radius of 0.018.
            Fragments.ChipAtImpact(run.Context, body, 0.004f, run.Bodies.Positions[body] - Vec2.Right, Vec2.Right, 5f);

            List<float> areas = PieceAreas(run, body);
            Assert.That(areas.Count, Is.InRange(1, 3));
            foreach (float area in areas)
            {
                Assert.That(MathF.Sqrt(area), Is.GreaterThanOrEqualTo(smallest));
            }
        }

        [Test]
        public void ChipAtImpact_Event_SaysWhereTheBodyWasStruckHowFastAndHowMuchBroke()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int body = TestGame.AddBody(run, 10f, 0f, 1f);

            // Struck on its left side: the way out of the body there points left.
            Fragments.ChipAtImpact(run.Context, body, 0.2f, run.Bodies.Positions[body] - Vec2.Right, Vec2.Right, 5f);

            ShatterEvent shatter = run.Events.Shatters[0];
            Assert.That(shatter.Kind, Is.EqualTo(ShatterKind.Impact));
            Assert.That(shatter.Speed, Is.EqualTo(5f));
            Assert.That(shatter.Broken, Is.EqualTo(0.2f).Within(Tolerance));
            Assert.That(shatter.Direction.X, Is.EqualTo(-1f).Within(Tolerance));
            Assert.That(shatter.Destroyed, Is.False);
        }

        [Test]
        public void Chip_Blast_IsNotAnImpactAndHasNoSpeed()
        {
            RunSimulation run = TestGame.NewRun(TestGame.Create());
            int body = TestGame.AddBody(run, 10f, 0f, 1f);

            Fragments.Chip(run.Context, body, 0.2f, Vec2.Right);

            ShatterEvent shatter = run.Events.Shatters[0];
            Assert.That(shatter.Kind, Is.EqualTo(ShatterKind.Blast));
            Assert.That(shatter.Speed, Is.EqualTo(0f));
            Assert.That(shatter.Broken, Is.EqualTo(0.2f).Within(Tolerance));
        }

        /// <summary>The areas of every body but one, biggest first.</summary>
        private static List<float> PieceAreas(RunSimulation run, int except)
        {
            List<float> areas = new List<float>();
            for (int i = 0; i < run.Bodies.Count; i++)
            {
                if (i != except)
                {
                    areas.Add(run.Bodies.Radii[i] * run.Bodies.Radii[i]);
                }
            }

            areas.Sort((a, b) => b.CompareTo(a));
            return areas;
        }
    }
}
