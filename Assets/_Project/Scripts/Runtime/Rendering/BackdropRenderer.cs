using UnityEngine;
using UnityEngine.Rendering;

namespace IncrementalGalaxy.Runtime.Rendering
{
    /// <summary>
    /// Draws the starfield behind the game with one full-screen triangle. The stars shrink as
    /// the camera's coverage grows, which makes zooming out visible even in empty space.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BackdropRenderer : MonoBehaviour
    {
        private const int TriangleVertices = 3;
        private const float WorldBoundsSize = 100000f;

        private static readonly int ViewCenterId = Shader.PropertyToID("_ViewCenter");
        private static readonly int ViewExtentsId = Shader.PropertyToID("_ViewExtents");
        private static readonly int ZoomLogId = Shader.PropertyToID("_ZoomLog");
        private static readonly int TimeId = Shader.PropertyToID("_BackdropTime");
        private static readonly int TintId = Shader.PropertyToID("_Tint");

        [SerializeField] private Material _material;

        private MaterialPropertyBlock _properties;
        private float _time;

        /// <summary>Natural log of how much the view has widened since the run began.</summary>
        public float ZoomLog { get; set; }

        /// <summary>Tints the nebula, usually with the current stage's accent colour.</summary>
        public Color Tint { get; set; } = new Color(0.4f, 0.5f, 0.9f);

        /// <summary>When false, the stars stop twinkling and the nebula stops drifting.</summary>
        public bool IsAnimated { get; set; } = true;

        private void OnEnable()
        {
            _properties = new MaterialPropertyBlock();
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        }

        private void Update()
        {
            if (IsAnimated)
            {
                _time += Time.unscaledDeltaTime;
            }
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera targetCamera)
        {
            if (targetCamera.cameraType != CameraType.Game || !targetCamera.orthographic)
            {
                return;
            }

            float halfHeight = targetCamera.orthographicSize;
            _properties.SetVector(ViewCenterId, targetCamera.transform.position);
            _properties.SetVector(ViewExtentsId, new Vector4(halfHeight * targetCamera.aspect, halfHeight, 0f, 0f));
            _properties.SetFloat(ZoomLogId, ZoomLog);
            _properties.SetFloat(TimeId, _time);
            _properties.SetColor(TintId, Tint);

            RenderParams renderParams = new RenderParams(_material)
            {
                camera = targetCamera,
                worldBounds = new Bounds(Vector3.zero, Vector3.one * WorldBoundsSize),
                matProps = _properties,
                layer = gameObject.layer,
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = false,
            };
            Graphics.RenderPrimitives(renderParams, MeshTopology.Triangles, TriangleVertices, 1);
        }

#if UNITY_EDITOR
        internal void Configure(Material material)
        {
            _material = material;
        }
#endif
    }
}
