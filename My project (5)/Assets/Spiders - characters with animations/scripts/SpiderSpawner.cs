using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderSpawner : MonoBehaviour
{
    public GameObject spiderPrefab;
    public Vector3 minBounds; 
    public Vector3 maxBounds; 
    public float spawnInterval = 3f;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            float x = Random.Range(minBounds.x, maxBounds.x);
            float y = minBounds.y;
            float z = Random.Range(minBounds.z, maxBounds.z);

            Vector3 spawnPos = new Vector3(x, y, z);
            Instantiate(spiderPrefab, spawnPos, Quaternion.identity);
        }
    }


// Update is called once per frame
void Update()
    {
        
    }
}
