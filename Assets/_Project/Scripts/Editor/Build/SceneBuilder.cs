using IncrementalGalaxy.Editor.Content;
using IncrementalGalaxy.Runtime.Bootstrap;
using IncrementalGalaxy.Runtime.Config;
using IncrementalGalaxy.Runtime.Input;
using IncrementalGalaxy.Runtime.Rendering;
using IncrementalGalaxy.Runtime.UI;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Editor.Build
{
    /// <summary>
    /// Builds the game's prefabs and scene from code. Every reference is wired here, once, and
    /// saved into the prefabs, so nothing looks anything up while the game runs. Rebuilding
    /// overwrites the prefabs and the scene.
    /// </summary>
    public static class SceneBuilder
    {
        private const string BodiesShaderPath = ProjectPaths.Shaders + "/Bodies.shader";
        private const string BackdropShaderPath = ProjectPaths.Shaders + "/Backdrop.shader";
        private const string BodiesMaterialPath = ProjectPaths.Placeholders + "/PH_Bodies.mat";
        private const string BackdropMaterialPath = ProjectPaths.Placeholders + "/PH_Backdrop.mat";
        private const string PostProfilePath = ProjectPaths.Placeholders + "/PH_PostProfile.asset";
        private const string CameraRigPrefabPath = ProjectPaths.Prefabs + "/CameraRig.prefab";
        private const string WorldPrefabPath = ProjectPaths.Prefabs + "/World.prefab";
        private const string InputPrefabPath = ProjectPaths.Prefabs + "/Input.prefab";
        private const string GamePrefabPath = ProjectPaths.Prefabs + "/Game.prefab";
        private const string UiPrefabPath = ProjectPaths.Prefabs + "/UI.prefab";
        private const string StyleSheetPath = ProjectPaths.Ui + "/Game.uss";
        private const string ThemePath = ProjectPaths.Ui + "/GameTheme.tss";
        private const string PanelSettingsPath = ProjectPaths.Ui + "/GamePanel.asset";
        private const int ReferenceWidth = 1920;
        private const int ReferenceHeight = 1080;
        private const float CameraDistance = 10f;
        private const float BaseOrthoSize = 9f;

        [MenuItem("Incremental Galaxy/Build/Rebuild Scene And Prefabs")]
        public static void Rebuild()
        {
            ProjectPaths.EnsureFolder(ProjectPaths.Prefabs);
            ProjectPaths.EnsureFolder(ProjectPaths.Placeholders);
            ProjectPaths.EnsureFolder(ProjectPaths.Scenes);

            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ProjectPaths.GameConfig);
            if (config == null)
            {
                Debug.LogError("No game config found. Run Incremental Galaxy/Content/Rebuild Placeholder Content first.");
                return;
            }

            EditorSceneManager.SaveOpenScenes();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            InputActionAsset actions = InputAssetBuilder.Build();
            Material bodiesMaterial = LoadOrCreateMaterial(BodiesMaterialPath, BodiesShaderPath);
            Material backdropMaterial = LoadOrCreateMaterial(BackdropMaterialPath, BackdropShaderPath);

            GameObject root = new GameObject("Game");
            GameBootstrap bootstrap = root.AddComponent<GameBootstrap>();

            CameraRig cameraRig = BuildCameraRig(root.transform);
            BuildWorld(root.transform, bodiesMaterial, backdropMaterial, out BodyRenderer bodies, out BackdropRenderer backdrop, out BurstEffects bursts);
            InputReader input = BuildInput(root.transform, actions, cameraRig.Camera);
            UiHost ui = BuildUi(root.transform);

            bootstrap.Configure(config, input, bodies, backdrop, cameraRig, bursts, ui);
            PrefabUtility.SaveAsPrefabAssetAndConnect(root, GamePrefabPath, InteractionMode.AutomatedAction);

            EditorSceneManager.SaveScene(scene, ProjectPaths.GameScene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ProjectPaths.GameScene, true) };
            AssetDatabase.SaveAssets();
            Debug.Log($"Scene and prefabs rebuilt: {ProjectPaths.GameScene}");
        }

        private static CameraRig BuildCameraRig(Transform parent)
        {
            GameObject rigObject = new GameObject("CameraRig");
            rigObject.transform.SetParent(parent, false);
            CameraRig rig = rigObject.AddComponent<CameraRig>();
            CinemachineImpulseSource impulseSource = rigObject.AddComponent<CinemachineImpulseSource>();
            impulseSource.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            impulseSource.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            impulseSource.ImpulseDefinition.ImpulseDuration = 0.2f;
            impulseSource.DefaultVelocity = new Vector3(0.6f, -0.8f, 0f);

            GameObject followObject = new GameObject("Follow Target");
            followObject.transform.SetParent(rigObject.transform, false);

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.transform.SetParent(rigObject.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 0f, -CameraDistance);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = BaseOrthoSize;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.allowHDR = true;
            UniversalAdditionalCameraData cameraData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<CinemachineBrain>();

            GameObject virtualObject = new GameObject("Virtual Camera");
            virtualObject.transform.SetParent(rigObject.transform, false);
            virtualObject.transform.localPosition = new Vector3(0f, 0f, -CameraDistance);
            CinemachineCamera virtualCamera = virtualObject.AddComponent<CinemachineCamera>();
            virtualCamera.Follow = followObject.transform;
            LensSettings lens = virtualCamera.Lens;
            lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
            lens.OrthographicSize = BaseOrthoSize;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 100f;
            virtualCamera.Lens = lens;

            // A little lag behind the player makes speed readable without feeling loose.
            CinemachinePositionComposer composer = virtualObject.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = CameraDistance;
            composer.Damping = new Vector3(0.28f, 0.28f, 0f);

            CinemachineImpulseListener listener = virtualObject.AddComponent<CinemachineImpulseListener>();
            listener.Gain = 1f;
            listener.Use2DDistance = true;

            GameObject volumeObject = new GameObject("Post Volume");
            volumeObject.transform.SetParent(rigObject.transform, false);
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = LoadOrCreatePostProfile();

            rig.Configure(camera, virtualCamera, impulseSource, followObject.transform);
            PrefabUtility.SaveAsPrefabAssetAndConnect(rigObject, CameraRigPrefabPath, InteractionMode.AutomatedAction);
            return rig;
        }

        private static void BuildWorld(Transform parent, Material bodiesMaterial, Material backdropMaterial, out BodyRenderer bodies, out BackdropRenderer backdrop, out BurstEffects bursts)
        {
            GameObject worldObject = new GameObject("World");
            worldObject.transform.SetParent(parent, false);
            bodies = worldObject.AddComponent<BodyRenderer>();
            bodies.Configure(bodiesMaterial);
            backdrop = worldObject.AddComponent<BackdropRenderer>();
            backdrop.Configure(backdropMaterial);

            GameObject burstObject = new GameObject("Bursts");
            burstObject.transform.SetParent(worldObject.transform, false);

            // The renderer is added first so there is a reference to set its material on.
            ParticleSystemRenderer particleRenderer = burstObject.AddComponent<ParticleSystemRenderer>();
            ParticleSystem particles = burstObject.AddComponent<ParticleSystem>();
            ConfigureBurstParticles(particles, particleRenderer);
            bursts = burstObject.AddComponent<BurstEffects>();
            bursts.Configure(particles);

            PrefabUtility.SaveAsPrefabAssetAndConnect(worldObject, WorldPrefabPath, InteractionMode.AutomatedAction);
        }

        private static void ConfigureBurstParticles(ParticleSystem particles, ParticleSystemRenderer particleRenderer)
        {
            ParticleSystem.MainModule main = particles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 0.45f;
            main.startSpeed = 0f;
            main.startSize = 0.12f;
            main.gravityModifier = 0f;
            main.maxParticles = 1500;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.enabled = false;

            ParticleSystem.LimitVelocityOverLifetimeModule drag = particles.limitVelocityOverLifetime;
            drag.enabled = true;
            drag.drag = 2.4f;
            drag.limit = 100f;

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = fade;

            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = particles.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.15f));

            // Unity's own default particle material and texture: a built-in, not project art.
            particleRenderer.sharedMaterial = GraphicsSettings.currentRenderPipeline.defaultParticleMaterial;
            particleRenderer.sortingOrder = 10;
        }

        private static InputReader BuildInput(Transform parent, InputActionAsset actions, Camera camera)
        {
            GameObject inputObject = new GameObject("Input");
            inputObject.transform.SetParent(parent, false);
            InputReader reader = inputObject.AddComponent<InputReader>();
            reader.Configure(
                actions,
                InputAssetBuilder.Reference(InputAssetBuilder.Move),
                InputAssetBuilder.Reference(InputAssetBuilder.Aim),
                InputAssetBuilder.Reference(InputAssetBuilder.Point),
                InputAssetBuilder.Reference(InputAssetBuilder.Dash),
                InputAssetBuilder.Reference(InputAssetBuilder.Surge),
                InputAssetBuilder.Reference(InputAssetBuilder.Shockwave),
                InputAssetBuilder.Reference(InputAssetBuilder.Pause),
                InputAssetBuilder.Reference(InputAssetBuilder.Back),
                camera);

            // The camera lives in another prefab. This instance keeps the reference as an override,
            // and the Game prefab that holds both prefabs stores it.
            PrefabUtility.SaveAsPrefabAssetAndConnect(inputObject, InputPrefabPath, InteractionMode.AutomatedAction);
            PrefabUtility.RecordPrefabInstancePropertyModifications(reader);
            return reader;
        }

        private static UiHost BuildUi(Transform parent)
        {
            StyleSheet styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StyleSheetPath);
            if (styleSheet == null)
            {
                Debug.LogError($"Style sheet not found at {StyleSheetPath}.");
            }

            GameObject uiObject = new GameObject("UI");
            uiObject.transform.SetParent(parent, false);
            UIDocument document = uiObject.AddComponent<UIDocument>();
            document.panelSettings = LoadOrCreatePanelSettings();
            UiHost host = uiObject.AddComponent<UiHost>();
            host.Configure(document, styleSheet);
            PrefabUtility.SaveAsPrefabAssetAndConnect(uiObject, UiPrefabPath, InteractionMode.AutomatedAction);
            return host;
        }

        /// <summary>
        /// The UI is laid out for a 1080-pixel-high screen and scaled to fit the real one by
        /// height, so it keeps its proportions on wide and narrow windows alike.
        /// </summary>
        private static PanelSettings LoadOrCreatePanelSettings()
        {
            ProjectPaths.EnsureFolder(ProjectPaths.Ui);
            PanelSettings panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, PanelSettingsPath);
            }

            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(ReferenceWidth, ReferenceHeight);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 1f;
            EditorUtility.SetDirty(panel);
            return panel;
        }

        private static Material LoadOrCreateMaterial(string materialPath, string shaderPath)
        {
            Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderPath);
            if (shader == null)
            {
                Debug.LogError($"Shader not found at {shaderPath}.");
                return null;
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, materialPath);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
                EditorUtility.SetDirty(material);
            }

            return material;
        }

        /// <summary>Bloom makes the bright colours of stars glow, and a vignette frames the view.</summary>
        private static VolumeProfile LoadOrCreatePostProfile()
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(PostProfilePath);
            if (profile != null)
            {
                return profile;
            }

            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, PostProfilePath);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1f);
            bloom.intensity.Override(0.85f);
            bloom.scatter.Override(0.7f);
            AssetDatabase.AddObjectToAsset(bloom, profile);

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.22f);
            vignette.smoothness.Override(0.45f);
            AssetDatabase.AddObjectToAsset(vignette, profile);

            EditorUtility.SetDirty(profile);
            return profile;
        }
    }
}
