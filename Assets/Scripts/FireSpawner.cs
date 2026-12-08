using System.Collections.Generic;
using UnityEngine;

public class FireSpawner : MonoBehaviour
{
    public GameObject firePrefab;
    public float firstDelay = 4f;
    public float startInterval = 6f;
    public float minInterval = 2f;
    public float rampTime = 90f;
    public GameObject steamPrefab;

    float startTime, nextTime;

    void Awake()
    {
        Burnable.sharedFirePrefab = firePrefab;
        Burnable.steamPrefab = steamPrefab;
    }

    void Start()
    {
        startTime = Time.time;
        nextTime = Time.time + firstDelay;
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        if (Time.time < nextTime) return;

        float t = Mathf.Clamp01((Time.time - startTime) / rampTime);
        nextTime = Time.time + Mathf.Lerp(startInterval, minInterval, t);

        List<Burnable> healthy = new List<Burnable>();
        foreach (Burnable b in Burnable.All)
            if (b.state == Burnable.State.Healthy) healthy.Add(b);
        if (healthy.Count == 0) return;
        healthy[Random.Range(0, healthy.Count)].Ignite();
    }
}