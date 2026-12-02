using UnityEngine;

public class FireSpawner : MonoBehaviour
{
    public GameObject firePrefab;
    public float spawnInterval = 4f;
    public int maxCrops = 30;

    void Start()
    {
        InvokeRepeating(nameof(TrySpawnFire), 3f, spawnInterval);
    }

    void TrySpawnFire()
    {
        GameObject[] crops = GameObject.FindGameObjectsWithTag("Crop");
        if (crops.Length == 0) return;

        
        float fireChance = (float)crops.Length / maxCrops;

        if (Random.value <= fireChance)
        {
            GameObject targetCrop = crops[Random.Range(0, crops.Length)];
            Instantiate(firePrefab, targetCrop.transform.position, Quaternion.identity);
        }
    }
}