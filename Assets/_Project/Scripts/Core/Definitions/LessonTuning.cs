using System;

namespace IncrementalGalaxy.Core.Definitions
{
    /// <summary>
    /// When the game explains its rules during a run. Times are in seconds of the run and
    /// distances in player radii. All of it is placeholder (delegated design).
    /// A plain data object with public fields, so a config asset can hold it and the inspector can edit it.
    /// </summary>
    [Serializable]
    public sealed class LessonTuning
    {
        /// <summary>A lesson stays up this long before another may take its place. The design sets it: 4.5 seconds.</summary>
        public float ReadSeconds = 4.5f;

        // DESIGN-TBD: how much quiet to leave between two lessons about how the game works.

        /// <summary>
        /// A lesson about how the game works is held back until this long after the last such
        /// lesson began, so the lines do not come as a stream. One about what is happening to
        /// the player right now only waits for the last line to be read.
        /// </summary>
        public float QuietSeconds = 12f;

        /// <summary>Flying is explained in the first seconds of a run only.</summary>
        public float MoveWindowSeconds = 3f;

        /// <summary>The pull is explained once a run is this old: by then matter has drifted into the faint circle.</summary>
        public float ReachAfterSeconds = 6f;

        /// <summary>Growing is explained once the stage bar has filled this far, as a share of the bar.</summary>
        public float GrowAtProgress = 0.15f;

        /// <summary>The clock is explained when it has this long left.</summary>
        public float ClockAtSeconds = 15f;

        /// <summary>A rival this close, measured from its surface, is on screen and worth explaining.</summary>
        public float RivalNearDistance = 7f;

        /// <summary>A bigger body this close, measured from its surface, is explained: far enough out to steer round it.</summary>
        public float DangerNearDistance = 9f;

        /// <summary>"No room" is explained within this long of a body being turned away for room.</summary>
        public float NoRoomSeconds = 1.5f;
    }
}
