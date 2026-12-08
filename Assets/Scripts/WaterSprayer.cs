using UnityEngine;

public class WaterSprayer : MonoBehaviour
{
    public float maxWater = 100f;
    public float drainPerSecond = 15f;
    public float refillPerSecond = 40f;
    public float range = 10f;
    [Range(0.5f, 1f)] public float aimTolerance = 0.95f;
    public Transform[] refillPoints;
    public float refillRadius = 6f;
    public ParticleSystem sprayEffect;
    public AudioSource spraySound;
    public float sprayVolume = 0.6f;
    public float Water { get; private set; }
    public float WaterPercent { get { return Water / maxWater; } }
    public bool Spraying { get; private set; }
    public bool NearWater { get; private set; }

    Transform cam;

    void Start()
    {
        Water = maxWater;
        cam = Camera.main != null ? Camera.main.transform : GetComponentInChildren<Camera>().transform;
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
        Spraying = false;
        SetEffect(false);
        return;
        }

        NearWater = IsNearWater();
        Spraying = Input.GetMouseButton(0) && Water > 0f;

        if (Spraying)
        {
            Water = Mathf.Max(0f, Water - drainPerSecond * Time.deltaTime);
            DouseFires();
        }
        else if (NearWater)
        {
            Water = Mathf.Min(maxWater, Water + refillPerSecond * Time.deltaTime);
        }
        SetEffect(Spraying);
    }

    void DouseFires()
    {
        foreach (Burnable b in Burnable.All)
        {
            if (b.state != Burnable.State.Burning) continue;
            Vector3 to = (b.transform.position + Vector3.up * 0.5f) - cam.position;
            if (to.magnitude > range) continue;
            if (Vector3.Dot(cam.forward, to.normalized) < aimTolerance) continue;
            b.Douse(Time.deltaTime);
        }
    }

    bool IsNearWater()
    {
        foreach (Transform p in refillPoints)
            if (p != null && Vector3.Distance(transform.position, p.position) <= refillRadius) return true;
        return false;
    }

    void SetEffect(bool on)
    {
        if (sprayEffect != null)
        {
            if (on && !sprayEffect.isPlaying) sprayEffect.Play();
            if (!on && sprayEffect.isPlaying) sprayEffect.Stop();
        }
        if (spraySound != null)
        {
            if (on && !spraySound.isPlaying) spraySound.Play();
            float target = on ? sprayVolume : 0f;
            spraySound.volume = Mathf.MoveTowards(spraySound.volume, target, 4f * Time.unscaledDeltaTime);
            if (!on && spraySound.volume <= 0f) spraySound.Pause();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        if (refillPoints == null) return;
        foreach (Transform p in refillPoints)
            if (p != null) Gizmos.DrawWireSphere(p.position, refillRadius);
    }
}