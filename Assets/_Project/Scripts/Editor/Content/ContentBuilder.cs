using System.Collections.Generic;
using IncrementalGalaxy.Core.Definitions;
using IncrementalGalaxy.Core.Stats;
using IncrementalGalaxy.Runtime.Config;
using UnityEditor;
using UnityEngine;

namespace IncrementalGalaxy.Editor.Content
{
    /// <summary>
    /// Writes the placeholder content into config assets. Existing assets are updated in place,
    /// so references to them survive a rebuild. Hand edits to those assets are overwritten.
    /// </summary>
    public static class ContentBuilder
    {
        [MenuItem("Incremental Galaxy/Content/Rebuild Placeholder Content")]
        public static void Rebuild()
        {
            ProjectPaths.EnsureFolder(ProjectPaths.Bodies);
            ProjectPaths.EnsureFolder(ProjectPaths.Stages);

            Dictionary<string, BodyTypeConfig> bodiesById = new Dictionary<string, BodyTypeConfig>();
            List<BodyTypeConfig> bodies = new List<BodyTypeConfig>();
            foreach (BodySpec spec in PlaceholderContent.Bodies())
            {
                BodyTypeConfig asset = LoadOrCreate<BodyTypeConfig>($"{ProjectPaths.Bodies}/Body_{spec.Definition.Id}.asset");
                asset.Configure(spec.Definition, spec.Look, spec.ColorA, spec.ColorB, spec.Glow);
                EditorUtility.SetDirty(asset);
                bodies.Add(asset);
                bodiesById.Add(spec.Definition.Id, asset);
            }

            SimTuningConfig tuning = LoadOrCreate<SimTuningConfig>(ProjectPaths.SimTuning);
            tuning.Configure(new SimTuning());
            EditorUtility.SetDirty(tuning);

            SkillTreeConfig tree = LoadOrCreate<SkillTreeConfig>(ProjectPaths.SkillTree);
            tree.Configure(PlaceholderContent.SkillNodes());
            EditorUtility.SetDirty(tree);

            List<StageConfig> stages = new List<StageConfig>();
            List<StageSpec> stageSpecs = PlaceholderContent.Stages();
            for (int i = 0; i < stageSpecs.Count; i++)
            {
                StageSpec spec = stageSpecs[i];
                StageConfig asset = LoadOrCreate<StageConfig>($"{ProjectPaths.Stages}/Stage_{i}_{spec.Definition.Id}.asset");
                asset.Configure(spec.Definition, Spawns(spec, bodiesById), Traits(spec.Definition), spec.PlayerLook, spec.PlayerColorA, spec.PlayerColorB, spec.PlayerGlow, spec.Accent);
                EditorUtility.SetDirty(asset);
                stages.Add(asset);
            }

            GameConfig game = LoadOrCreate<GameConfig>(ProjectPaths.GameConfig);
            game.Configure(stages, bodies, tree, tuning, new LessonTuning(), PlaceholderContent.BaseStats());
            EditorUtility.SetDirty(game);
            AssetDatabase.SaveAssets();

            List<string> errors = DefinitionValidator.Validate(game.BuildDefinition());
            if (errors.Count == 0)
            {
                Debug.Log($"Placeholder content rebuilt: {stages.Count} stages, {bodies.Count} body types, {PlaceholderContent.SkillNodes().Count} skill nodes.");
                return;
            }

            foreach (string error in errors)
            {
                Debug.LogError("Placeholder content: " + error, game);
            }
        }

        internal static T LoadOrCreate<T>(string path)
            where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static List<SpawnEntry> Spawns(StageSpec spec, Dictionary<string, BodyTypeConfig> bodies)
        {
            return new List<SpawnEntry>
            {
                new SpawnEntry(bodies[spec.Dust], SpawnCategory.Dust),
                new SpawnEntry(bodies[spec.Rock], SpawnCategory.Rock),
                new SpawnEntry(bodies[spec.RichRock], SpawnCategory.Rock),
                new SpawnEntry(bodies[spec.Rival], SpawnCategory.Rival),
                new SpawnEntry(bodies[spec.Hazard], SpawnCategory.Hazard),
                new SpawnEntry(bodies["comet"], SpawnCategory.Comet),
            };
        }

        private static List<StatModifierEntry> Traits(StageDef definition)
        {
            List<StatModifierEntry> traits = new List<StatModifierEntry>();
            foreach (StatModifier trait in definition.Traits)
            {
                traits.Add(new StatModifierEntry(trait.Stat, trait.Op, trait.Value));
            }

            return traits;
        }
    }
}
