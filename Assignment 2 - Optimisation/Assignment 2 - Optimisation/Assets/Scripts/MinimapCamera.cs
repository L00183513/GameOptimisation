using UnityEngine;
using UnityEngine.UI;

// A mini-map: a second camera looking straight down from above the player,
// drawn into a texture that can be shown in a corner of the screen.
// Put this on the Main Camera. "Minimap Image" is optional (a UI RawImage).
public class MinimapCamera : MonoBehaviour
{
    public RawImage minimapImage;           // where to show the map (optional)
    public int resolution = 2048;           // size of the map texture in pixels
    public float height = 120f;             // how high above the player the map camera sits

    Camera mapCamera;

    void Start()
    {
        // Make the texture the map is drawn into
        RenderTexture texture = new RenderTexture(resolution, resolution, 24);

        // Make a second camera looking straight down
        GameObject go = new GameObject("Minimap Camera");
        mapCamera = go.AddComponent<Camera>();
        mapCamera.targetTexture = texture;
        mapCamera.farClipPlane = 10000f;
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        if (minimapImage != null) minimapImage.texture = texture;
    }

    void LateUpdate()
    {
        // Keep the map camera above the player
        mapCamera.transform.position = transform.position + Vector3.up * height;
    }
}
