using UnityEngine.SceneManagement;

namespace IncrementalGalaxy.Editor.Build
{
    /// <summary>
    /// Questions about the scenes open in the editor.
    /// </summary>
    internal static class OpenScenes
    {
        /// <summary>
        /// True when any open scene has changes that are not saved. Unity answers a build or a
        /// test run in that state with a dialog. A script that started one can't dismiss it and
        /// would wait for ever, so callers check first and say so instead.
        /// </summary>
        public static bool HaveUnsavedChanges()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).isDirty)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
