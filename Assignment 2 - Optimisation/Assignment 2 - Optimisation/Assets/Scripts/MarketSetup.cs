using UnityEngine;

// Gives every prop under this object its own slightly different colour tint,
// so the market doesn't look too uniform, and adds PropHighlight to some of them.
// Put this on a Ground object.
public class MarketSetup : MonoBehaviour
{
    [Range(0f, 0.3f)] public float tintVariation = 0.08f;  // how different each prop's colour can be
    public int highlightCount = 400;                        // how many props get PropHighlight


    // Chache Shader Properties
    static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
    static readonly int ColorID = Shader.PropertyToID("_Color");

    void Start()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        // Resure one property rather than creating one per renderer
        MaterialPropertyBlock block = new MaterialPropertyBlock();  

        int added = 0;

        foreach (Renderer rend in renderers)
        {
            // Share materials without creating instances
            Material[] mats = rend.sharedMaterials;

            for (int i = 0; i < mats.Length; i++)
            {
                float v = 1f - Random.Range(0f, tintVariation);

                Color tint = new Color(
                    v,
                    v * Random.Range(0.97f, 1f),
                    v * Random.Range(0.94f, 1f)
                    );

                // Clear material property values
                block.Clear();

                block.SetColor(BaseColorID, tint);
                block.SetColor(ColorID, tint);

                // Apply the colour to this material only
                rend.SetPropertyBlock(block, i);
            }

           

            // Add the highlight effect to the first few props
            if (added < highlightCount)
            {
                rend.gameObject.AddComponent<PropHighlight>();
                added++;
            }
        }
    }
}
