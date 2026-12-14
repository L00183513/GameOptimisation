using UnityEngine;

// Gives every prop under this object its own slightly different colour tint,
// so the market doesn't look too uniform, and adds PropHighlight to some of them.
// Put this on a Ground object.
public class MarketSetup : MonoBehaviour
{
    [Range(0f, 0.3f)] public float tintVariation = 0.08f;  // how different each prop's colour can be
    public int highlightCount = 400;                        // how many props get PropHighlight

    void Start()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        int added = 0;

        foreach (Renderer rend in renderers)
        {
            // Give each material on this renderer its own colour tint
            Material[] mats = rend.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                float v = 1f - Random.Range(0f, tintVariation);
                mats[i].color = new Color(v, v * Random.Range(0.97f, 1f), v * Random.Range(0.94f, 1f));
            }
            rend.materials = mats;

            // Add the highlight effect to the first few props
            if (added < highlightCount)
            {
                rend.gameObject.AddComponent<PropHighlight>();
                added++;
            }
        }
    }
}
