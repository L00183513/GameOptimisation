using UnityEngine;

// Drops market goods (barrels, vases, crates) from the sky around this object.
// Each item lands, sits for a few seconds, then disappears.
// Put this on an empty GameObject in the market, and drag some prefabs
// from the Medieval Props Pack into "Item Prefabs".
public class MarketSpawner : MonoBehaviour
{
    public GameObject[] itemPrefabs;      // the props to drop
    public float itemsPerSecond = 40f;    // how many items appear each second
    public float spawnRadius = 30f;       // how far from this object they can appear
    public float dropHeight = 15f;        // how high above the ground they start
    public float itemLifetime = 5f;       // seconds before an item disappears

    float timer;                          // counts up to the next item

    void Update()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0) return;

        timer += Time.deltaTime;
        float timeBetweenItems = 1f / itemsPerSecond;

        // Spawn as many items as are due this frame
        while (timer >= timeBetweenItems)
        {
            timer -= timeBetweenItems;

            // Pick a random prefab and a random spot in a circle around this object
            GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            Vector3 position = transform.position + new Vector3(offset.x, dropHeight, offset.y);

            // Create the item
            GameObject item = Instantiate(prefab, position, Random.rotation);

            // Make sure it falls
            Rigidbody body = item.GetComponent<Rigidbody>();
            if (body == null) body = item.AddComponent<Rigidbody>();

            // Remove it after a few seconds
            Destroy(item, itemLifetime);
        }
    }
}
