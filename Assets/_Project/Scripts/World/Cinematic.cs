using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Zahret
{
    /// <summary>Bloom وتلوين سينمائي، وانعكاس مستوٍ للشارع المبلول.</summary>
    public class Cinematic : MonoBehaviour
    {
        const int RoadLayer = 4;
        Camera main, mirror;
        UniversalAdditionalCameraData data;
        Volume volume;
        RenderTexture target;

        public void Init(Camera mainCamera)
        {
            main = mainCamera;
            data = main.GetUniversalAdditionalCameraData();
            volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = Resources.Load<VolumeProfile>("Film");

            target = new RenderTexture(Screen.width / 2, Screen.height / 2, 16);
            mirror = new GameObject("MirrorCamera").AddComponent<Camera>();
            mirror.transform.SetParent(transform, false);
            mirror.targetTexture = target;
            mirror.cullingMask = ~(1 << RoadLayer);
            Shader.SetGlobalTexture("_ZahretReflection", target);
            RenderPipelineManager.beginCameraRendering += Before;
            RenderPipelineManager.endCameraRendering += After;
        }

        void LateUpdate()
        {
            bool on = SaveSystem.Data.effects;
            data.renderPostProcessing = on;
            mirror.enabled = on;
            if (!on) return;
            mirror.depth = main.depth - 1;
            mirror.clearFlags = main.clearFlags;
            mirror.backgroundColor = main.backgroundColor;
            mirror.farClipPlane = 180;
            var flip = Matrix4x4.Scale(new Vector3(1, -1, 1));
            mirror.worldToCameraMatrix = main.worldToCameraMatrix * flip;
            var normal = mirror.worldToCameraMatrix.MultiplyVector(Vector3.up).normalized;
            var point = mirror.worldToCameraMatrix.MultiplyPoint(new Vector3(0, 0.03f, 0));
            mirror.projectionMatrix = main.CalculateObliqueMatrix(new Vector4(normal.x, normal.y, normal.z, -Vector3.Dot(point, normal)));
        }

        void Before(ScriptableRenderContext context, Camera cam)
        {
            Shader.SetGlobalFloat("_ZahretReflectionOn", cam == main && SaveSystem.Data.effects ? 1 : 0);
            if (cam == mirror) GL.invertCulling = true;
        }

        void After(ScriptableRenderContext context, Camera cam) { if (cam == mirror) GL.invertCulling = false; }

        void OnDestroy()
        {
            RenderPipelineManager.beginCameraRendering -= Before;
            RenderPipelineManager.endCameraRendering -= After;
            GL.invertCulling = false;
            if (target != null) target.Release();
        }
    }
}
