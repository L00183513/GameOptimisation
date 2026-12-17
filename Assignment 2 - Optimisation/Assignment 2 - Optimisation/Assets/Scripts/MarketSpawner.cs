using UnityEngine;
using System.Collections.Generic;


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

    public int poolSize = 100;


    private List<GameObject> objectPool = new List<GameObject>();

    void Start()
    {
        if(itemPrefabs==null|| itemPrefabs.Length==0) return;
        for( int i=0; i <poolSize;i ++)
        {
            GameObject prefab =itemPrefabs[Random.Range(0, itemPrefabs.Length)];
            GameObject item = Instantiate(prefab);
            item.SetActive(false);
            objectPool.Add(item);
        }
    }


    float timer;                          // counts up to the next item

    void Update()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0) return;
        if(itemsPerSecond<=0) return;

        timer += Time.deltaTime;
        float timeBetweenItems = 1f / itemsPerSecond;

        // Spawn as many items as are due this frame
        while (timer >= timeBetweenItems)
        {
            timer -= timeBetweenItems;
 
            SpawnItem();
        }
    }
    void SpawnItem()
    {
        GameObject item = null;
        foreach (GameObject pooledItem in objectPool)
        {
            if(!pooledItem.activeInHierarchy)
            {
                item=pooledItem;
                break;
            }
        }
        if (item==null)
        {
            GameObject prefab =itemPrefabs[Random.Range(0, itemPrefabs.Length)];
            item=Instantiate(prefab);
            item.SetActive(false);
            objectPool.Add(item);
        }
        Vector2 offset = Random.insideUnitCircle*spawnRadius;
        Vector3 position = transform.position + new Vector3(offset.x, dropHeight, offset.y);
        item.transform.position=position;
        item.transform.rotation=Random.rotation;
        Rigidbody body = item.GetComponent<Rigidbody>();
        if(body==null)
        {
            body = item.AddComponent<Rigidbody>();
        }
        body.linearVelocity=Vector3.zero;
        body.angularVelocity=Vector3.zero;
        item.SetActive(true);
        StartCoroutine(DeactiveAfterTime(item, itemLifetime));
    }

    System.Collections.IEnumerator DeactiveAfterTime(GameObject item, float delay)
    {
        yield return new WaitForSeconds(delay);
        item.SetActive(false);
    }
}
