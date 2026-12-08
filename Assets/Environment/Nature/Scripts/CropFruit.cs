using UnityEngine;

public class CropFruit : MonoBehaviour
{
    [Header("Fruit Settings")]
    public GameObject[] fruitVisuals;
    public int fruitYield = 3;
    public float growTime = 15f;

    [Header("State")]
    public bool isBurnt = false;
    public bool hasFruit = false;

    private float timer = 0f;

    void Start()
    {
        SetFruitVisible(false);
    }

    void Update()
    {
        if (isBurnt || hasFruit) return;

        timer += Time.deltaTime;
        if (timer >= growTime)
        {
            hasFruit = true;
            SetFruitVisible(true);
        }
    }

    public void BurnCrop()
    {
        isBurnt = true;
        hasFruit = false;
        timer = 0f;
        SetFruitVisible(false);
    }

    public int Harvest()
    {
        if (isBurnt || !hasFruit) return 0;

        hasFruit = false;
        timer = 0f;
        SetFruitVisible(false);
        return fruitYield;
    }

    void SetFruitVisible(bool visible)
    {
        if (fruitVisuals == null) return;
        foreach (GameObject fruit in fruitVisuals)
        {
            if (fruit != null) fruit.SetActive(visible);
        }
    }
}