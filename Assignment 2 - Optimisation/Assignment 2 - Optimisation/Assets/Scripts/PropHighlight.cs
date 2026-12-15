using UnityEngine;

// Highlights props when the player gets close to them.
public class PropHighlight : MonoBehaviour
{
    public float highlightRange = 15f; // how close the camera has to be
    public Color nearColour = new Color(1f, 0.85f, 0.6f);
    public Color farColour = Color.white;

    private Transform playerCamera;
    private Renderer propRenderer;
    private MaterialPropertyBlock properties;
    private bool highlighted = false;

    void Start()
    {
        // Find the camera once instead of every frame.
        Camera cam = Camera.main;

        if (cam != null)
            playerCamera = cam.transform;

        // Get the renderer once.
        propRenderer = GetComponent<Renderer>();

        properties = new MaterialPropertyBlock();
    }

    void Update()
    {
        if (playerCamera == null || propRenderer == null) // Null Reference (Thanks Mohawk!)
            return;

        float distance = Vector3.Distance(transform.position, playerCamera.position);

        bool closeToPlayer = distance < highlightRange;

        // Only change the colour when needed.
        if (closeToPlayer != highlighted)
        {
            highlighted = closeToPlayer;

            Color newColour = highlighted ? nearColour : farColour;

            properties.Clear();
            properties.SetColor("_BaseColor", newColour);
            properties.SetColor("_Color", newColour);

            for (int i = 0; i < propRenderer.sharedMaterials.Length; i++)
            {
                propRenderer.SetPropertyBlock(properties, i);
            }
        }
    }
}