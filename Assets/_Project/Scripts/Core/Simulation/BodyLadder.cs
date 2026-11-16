using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// The ladder bodies climb as they grow: each stage's rock is one rung (asteroid, planetoid,
    /// rocky planet, gas giant, star, ...). A body's real size is its size against the player,
    /// scaled by how far the player has grown this run. When a body grows into the size of a higher
    /// rung, it becomes that rung's kind of body, so a gas giant that merges up to a star's size
    /// becomes a star. Rich bodies climb the rich rungs.
    /// </summary>
    internal sealed class BodyLadder
    {
        private readonly int[] _rock;
        private readonly int[] _richRock;
        private readonly int[] _rungOfType;
        private readonly double[] _stageStartLogScale;
        private readonly double _rungStart;

        public BodyLadder(GameDefinition definition)
        {
            IReadOnlyList<StageDef> stages = definition.Stages;
            IReadOnlyList<BodyTypeDef> types = definition.BodyTypes;
            _rock = new int[stages.Count];
            _richRock = new int[stages.Count];
            _rungOfType = new int[types.Count];
            _stageStartLogScale = new double[stages.Count];
            _rungStart = Math.Log(Math.Max(definition.Tuning.CaptureMinRatio, 0.0001f));
            Array.Fill(_rungOfType, -1);

            double logScale = 0d;
            for (int s = 0; s < stages.Count; s++)
            {
                _stageStartLogScale[s] = logScale;
                logScale += 0.5d * Math.Log(Math.Max(stages[s].MassFactor, 1.01f));
                _rock[s] = -1;
                _richRock[s] = -1;
                IReadOnlyList<SpawnEntryDef> spawns = stages[s].Spawns;
                for (int k = 0; k < spawns.Count; k++)
                {
                    if (spawns[k].Category != SpawnCategory.Rock)
                    {
                        continue;
                    }

                    int type = spawns[k].TypeIndex;
                    bool rich = types[type].IsRich;
                    if (rich && _richRock[s] < 0)
                    {
                        _richRock[s] = type;
                    }
                    else if (!rich && _rock[s] < 0)
                    {
                        _rock[s] = type;
                    }

                    if (_rungOfType[type] < 0)
                    {
                        _rungOfType[type] = s;
                    }
                }
            }
        }

        /// <summary>
        /// Notes how far the player had grown when it entered a stage, so the rungs line up with
        /// the player's real growth, skill tree included. Stages not reached yet are estimated.
        /// </summary>
        public void RecordStageStart(int stage, double playerLogScale)
        {
            if (stage < 0 || stage >= _stageStartLogScale.Length)
            {
                return;
            }

            double shift = playerLogScale - _stageStartLogScale[stage];
            for (int s = stage; s < _stageStartLogScale.Length; s++)
            {
                _stageStartLogScale[s] += shift;
            }
        }

        /// <summary>
        /// The kind of body a body should be at its size, or its own kind when it is on no rung or
        /// hasn't grown past it. Bodies only climb: shrinking never turns a star back into a planet.
        /// </summary>
        public int TypeFor(int type, float radius, double playerLogScale, bool isRich)
        {
            int current = _rungOfType[type];
            if (current < 0 || radius <= 0f)
            {
                return type;
            }

            double realLog = Math.Log(radius) + playerLogScale;
            int rung = current;
            for (int s = current + 1; s < _stageStartLogScale.Length; s++)
            {
                if (realLog >= _stageStartLogScale[s] + _rungStart)
                {
                    rung = s;
                }
            }

            if (rung == current)
            {
                return type;
            }

            int climbed = isRich ? _richRock[rung] : _rock[rung];
            return climbed >= 0 ? climbed : type;
        }
    }
}
