using UnityEngine;

[ExecuteAlways]
public class CCTVRenderLink : MonoBehaviour
{
    [Header("References")]
    public Camera cctvCamera;
    public Renderer monitorRenderer; 
    public string screenTexProperty = "_ScreenTex";

    [Header("RenderTexture Settings")]
    public int width = 1024;
    public int height = 1024;
    public int depth = 16;

    RenderTexture rt;
    int propId;

    void OnEnable()
    {
        propId = Shader.PropertyToID(screenTexProperty);
        Setup();
    }

    void OnDisable()
    {
        Cleanup();
    }

    void OnValidate()
    {
        propId = Shader.PropertyToID(screenTexProperty);
        Setup();
    }

    void Setup()
    {
        if (!cctvCamera || !monitorRenderer) return;

        if (rt == null || rt.width != width || rt.height != height)
        {
            Cleanup();
            rt = new RenderTexture(width, height, depth)
            {
                name = $"RT_{cctvCamera.name}_{width}x{height}",
                useMipMap = false,
                autoGenerateMips = false
            };
            rt.Create();
        }

        if (cctvCamera.targetTexture != rt)
            cctvCamera.targetTexture = rt;

        var mat = Application.isPlaying ? monitorRenderer.material : monitorRenderer.sharedMaterial;
        if (mat != null && mat.HasProperty(propId))
            mat.SetTexture(propId, rt);
    }

    void Cleanup()
    {
        if (cctvCamera != null && cctvCamera.targetTexture == rt)
            cctvCamera.targetTexture = null;

        if (rt != null)
        {
            if (rt.IsCreated()) rt.Release();
            DestroyImmediate(rt);
            rt = null;
        }
    }
}
