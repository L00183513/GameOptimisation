using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

public class MinimapCamera : MonoBehaviour
{
    public RawImage minimapImage;
    public int resolution = 128; 
    public float height = 120f;
    public float viewSize = 40f;             // half the world height shown on the map
    public LayerMask cullingMask = ~0;       // set this to only the layers the map needs
    public float updateInterval = 0.05f;     // 0 = render every frame
    public int rendererIndex = -1;           // optional: index of a lightweight URP renderer

    Camera mapCamera;
    RenderTexture texture;
    Transform camTransform;
    float nextRender;
    float texel;

    void Start()
    {
        texture = new RenderTexture(resolution, resolution, 16, RenderTextureFormat.ARGB32)
        {
            antiAliasing = 1,
            useMipMap = false,
            filterMode = FilterMode.Bilinear
        };
        texture.Create();

        var go = new GameObject("Minimap Camera");
        camTransform = go.transform;
        camTransform.rotation = Quaternion.Euler(90f, 0f, 0f);

        mapCamera = go.AddComponent<Camera>();
        mapCamera.orthographic = true;
        mapCamera.orthographicSize = viewSize;
        mapCamera.nearClipPlane = 0.3f;
        mapCamera.farClipPlane = height + 50f;
        mapCamera.cullingMask = cullingMask;
        mapCamera.clearFlags = CameraClearFlags.SolidColor;
        mapCamera.backgroundColor = Color.black;
        mapCamera.allowHDR = false;
        mapCamera.allowMSAA = false;
        mapCamera.targetTexture = texture;

        var data = mapCamera.GetUniversalAdditionalCameraData();
        data.renderShadows = false;
        data.renderPostProcessing = false;
        data.requiresDepthTexture = false;
        data.requiresColorTexture = false;
        data.antialiasing = AntialiasingMode.None;
        if (rendererIndex >= 0) data.SetRenderer(rendererIndex);

        // We trigger renders manually so we can throttle them
        mapCamera.enabled = false;

        texel = (viewSize * 2f) / resolution;

        if (minimapImage != null) minimapImage.texture = texture;
    }

    void LateUpdate()
    {
        if (Time.unscaledTime < nextRender) return;
        nextRender = Time.unscaledTime + updateInterval;

        // Snap to texel size so the map doesn't shimmer while moving
        Vector3 p = transform.position;
        p.x = Mathf.Round(p.x / texel) * texel;
        p.z = Mathf.Round(p.z / texel) * texel;
        p.y += height;
        camTransform.position = p;

        mapCamera.Render();
    }

    void OnDestroy()
    {
        if (camTransform != null) Destroy(camTransform.gameObject);
        if (texture != null)
        {
            texture.Release();
            Destroy(texture);
        }
    }
}