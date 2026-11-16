using UnityEditor;

namespace IncrementalGalaxy.Editor.Content
{
    /// <summary>
    /// Where the editor build scripts put the assets they generate.
    /// </summary>
    internal static class ProjectPaths
    {
        public const string Root = "Assets/_Project";
        public const string Config = Root + "/Config";
        public const string Bodies = Config + "/Bodies";
        public const string Stages = Config + "/Stages";
        public const string GameConfig = Config + "/GameConfig.asset";
        public const string SimTuning = Config + "/SimTuning.asset";
        public const string SkillTree = Config + "/SkillTree.asset";
        public const string Prefabs = Root + "/Prefabs";
        public const string Placeholders = Root + "/Placeholders";
        public const string Scenes = Root + "/Scenes";
        public const string Shaders = Root + "/Shaders";
        public const string Ui = Root + "/UI";
        public const string Input = Root + "/Input";
        public const string GameScene = Scenes + "/Game.unity";

        /// <summary>Creates a folder and any missing parents through the asset database.</summary>
        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
        }
    }
}
