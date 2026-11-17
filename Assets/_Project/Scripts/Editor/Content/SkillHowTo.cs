using System.Collections.Generic;

namespace IncrementalGalaxy.Editor.Content
{
    /// <summary>
    /// One line for every skill node on how the player uses it or sees it at work in a run.
    /// Placeholder wording (delegated design, see Docs/Prototype/DesignDecisions.md). "{move}",
    /// "{dash}", "{surge}" and "{shockwave}" are replaced by the player's own controls.
    /// </summary>
    internal static class SkillHowTo
    {
        private const string Reach = "The faint circle around you is your reach. It grows.";
        private const string Pull = "Matter inside your reach comes to you faster.";
        private const string Mass = "Always on. Everything you absorb grows you more.";
        private const string Stage = "The stage bar under the clock fills with less matter.";
        private const string Slot = "A body that reaches you takes a free slot and orbits you.";
        private const string Income = "Every body in your orbit pays stardust each second.";
        private const string Stardust = "Always on. Everything that pays stardust pays more.";
        private const string Clock = "The clock at the top starts higher.";
        private const string Matter = "Always on. There is more around you to absorb.";
        private const string Rich = "Rich bodies glow. They weigh more, and pay triple in orbit.";

        private static readonly Dictionary<string, string> Lines = new Dictionary<string, string>
        {
            ["core"] = "Matter inside the faint circle around you drifts in.",

            ["g_reach"] = Reach,
            ["g_pull"] = Pull,
            ["g_calm"] = "Bigger bodies, ringed in red, drag you in less.",
            ["g_well"] = Reach,
            ["g_grip"] = "Bodies ringed in orange are too big to absorb. Fewer are now.",
            ["g_crush"] = Pull,

            ["m_core"] = Mass,
            ["m_spark"] = Mass,
            ["m_accrete"] = Mass,
            ["m_ease"] = Stage,
            ["m_runaway"] = Mass,
            ["m_furnace"] = Mass,
            ["m_compress"] = Stage,
            ["m_singularity"] = Mass,

            ["o_slot"] = Slot,
            ["o_income"] = Income,
            ["o_sling"] = "A taken body wears a ring in your colour. Fly close to it.",
            ["o_heavy"] = Income,
            ["o_rings"] = Slot,
            ["o_resonance"] = Income,
            ["o_prism"] = Stardust,
            ["o_golden"] = Stardust,
            ["o_arms"] = Slot,

            ["t_long"] = Clock,
            ["t_wind"] = "Each time you evolve, the clock gets time back.",
            ["t_skin"] = "A hit by a body ringed in red costs less time.",
            ["t_comets"] = "Bright bodies with tails cross space. Absorb one for time.",
            ["t_shield"] = "A ring around you shows the hit you can still take.",
            ["t_tails"] = "Each comet you absorb gives more time.",
            ["t_deep"] = Clock,

            ["c_dust"] = Matter,
            ["c_veins"] = Rich,
            ["c_fields"] = Matter,
            ["c_nebula"] = Matter,
            ["c_belt"] = Rich,
            ["c_core"] = Matter,

            ["a_thrust"] = "{move} to fly. A faster ram breaks more off a rival.",
            ["a_dash"] = "Press {dash} while moving. It shatters any rival you hit.",
            ["a_dash_cd"] = "Press {dash} again sooner.",
            ["a_surge"] = "Aim, then press {surge}: a far-reaching cone of pull.",
            ["a_surge_len"] = "The cone of pull stays open longer.",
            ["a_surge_cd"] = "Press {surge} again sooner.",
            ["a_shock"] = "Press {shockwave} when rivals crowd you, or by a body that took yours.",
            ["a_shock_r"] = "The blast reaches further.",
            ["a_shock_cd"] = "Press {shockwave} again sooner.",

            ["x_systems"] = "Bodies in your orbit catch moons of their own. Each one pays.",
            ["x_orbits"] = "Evolve with a full orbit: every body in it adds time.",
            ["x_salvage"] = "Ram or dash a rival: a number pops up where it breaks.",

            ["r_assist"] = "Every Orbit level you buy makes you a little faster.",
            ["r_dilation"] = "Every Gravity level you buy adds to the clock.",
            ["r_metals"] = "Every Cosmos level you buy adds to your growth.",
        };

        /// <summary>The line for a node, or nothing for a node that has none yet.</summary>
        public static string For(string nodeId)
        {
            return Lines.TryGetValue(nodeId, out string line) ? line : string.Empty;
        }
    }
}
