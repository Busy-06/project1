using UnityEngine;

public class CropSpawner : MonoBehaviour
{
    public GameObject cropPrefab; 
    public int rows = 5;
    public int columns = 6;
    public float spacing = 3f;

    void Start()
    {
        for (int x = 0; x < rows; x++)
        {
            for (int z = 0; z < columns; z++)
            {
                Vector3 pos = new Vector3(x * spacing - 7f, 0.8f, z * spacing - 7f);
                Instantiate(cropPrefab, pos, Quaternion.identity);
            }
        }
    }
}