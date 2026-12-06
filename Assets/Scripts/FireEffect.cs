using UnityEngine;

public class FireEffect : MonoBehaviour
{
    public Light fireLight;
    public float baseIntensity = 2f;
    public float flickerAmount = 0.6f;
    public float flickerSpeed = 8f;
    public AudioSource crackle;

    float seed;

    void Start()
    {
        seed = Random.value * 100f;
        if (crackle != null && crackle.clip != null)
        {
            crackle.loop = true;
            crackle.spatialBlend = 1f;
            crackle.pitch = Random.Range(0.9f, 1.1f);
            crackle.time = Random.value * crackle.clip.length;
            crackle.Play();
        }
    }

    void Update()
    {
        if (fireLight == null) return;
        float n = Mathf.PerlinNoise(seed, Time.time * flickerSpeed);
        fireLight.intensity = baseIntensity + (n - 0.5f) * 2f * flickerAmount;
    }
}