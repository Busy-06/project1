using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float gameLength = 120f;
    public float failPercent = 30f;
    public float bronzePercent = 40f;
    public float silverPercent = 60f;
    public float goldPercent = 80f;

    public bool Playing { get; private set; }

    float timeLeft;
    bool won;
    int stars;
    WaterSprayer sprayer;
    GUIStyle style;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        timeLeft = gameLength;
        Playing = true;
        sprayer = FindFirstObjectByType<WaterSprayer>();
    }

    void Update()
    {
        if (!Playing)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        timeLeft -= Time.deltaTime;
        float saved = SavedPercent();

        if (saved < failPercent) End(false);
        else if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            End(saved >= bronzePercent);
        }
    }

    float SavedPercent()
    {
        int total = Burnable.All.Count;
        if (total == 0) return 100f;
        int burnt = 0;
        foreach (Burnable b in Burnable.All)
            if (b.state == Burnable.State.Burnt) burnt++;
        return 100f * (total - burnt) / total;
    }

    int BurningCount()
    {
        int n = 0;
        foreach (Burnable b in Burnable.All)
            if (b.state == Burnable.State.Burning) n++;
        return n;
    }

    void End(bool win)
    {
        Playing = false;
        won = win;
        float saved = SavedPercent();
        stars = saved >= goldPercent ? 3 : saved >= silverPercent ? 2 : saved >= bronzePercent ? 1 : 0;
        Time.timeScale = 0f;
    }

    // Placeholder HUD so the game works now. UI person can replace this with a proper canvas.
    void OnGUI()
    {
        if (style == null) style = new GUIStyle(GUI.skin.label);
        int w = Screen.width, h = Screen.height;
        style.fontSize = Mathf.RoundToInt(h * 0.035f);
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, w, 60), "Time: " + Mathf.CeilToInt(timeLeft) + "s");
        GUI.Label(new Rect(20, 20 + style.fontSize * 1.3f, w, 60), "Forest saved: " + Mathf.RoundToInt(SavedPercent()) + "%");
        GUI.Label(new Rect(20, 20 + style.fontSize * 2.6f, w, 60), "Fires burning: " + BurningCount());

        GUI.DrawTexture(new Rect(w / 2 - 3, h / 2 - 3, 6, 6), Texture2D.whiteTexture);

        if (sprayer != null)
        {
            float barW = w * 0.3f, barH = h * 0.03f;
            Rect bar = new Rect((w - barW) / 2, h - barH - 30, barW, barH);
            GUI.color = new Color(0, 0, 0, 0.6f);
            GUI.DrawTexture(bar, Texture2D.whiteTexture);
            GUI.color = new Color(0.2f, 0.6f, 1f);
            GUI.DrawTexture(new Rect(bar.x, bar.y, barW * sprayer.WaterPercent, barH), Texture2D.whiteTexture);
            GUI.color = Color.white;
            style.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(bar.x, bar.y - style.fontSize * 1.4f, barW, style.fontSize * 1.4f),
                sprayer.NearWater ? "WATER (refilling)" : "WATER");
        }

        if (gameLength - timeLeft < 10f && Playing)
        {
            style.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(0, h * 0.15f, w, 60), "Hold left mouse to spray. Refill at the river.");
        }

        if (!Playing)
        {
            GUI.color = new Color(0, 0, 0, 0.7f);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = Mathf.RoundToInt(h * 0.08f);
            GUI.Label(new Rect(0, h * 0.25f, w, h * 0.12f), won ? "YOU SAVED THE FOREST" : "THE FIRE WON");
            style.fontSize = Mathf.RoundToInt(h * 0.045f);
            GUI.Label(new Rect(0, h * 0.42f, w, h * 0.08f), "Saved: " + Mathf.RoundToInt(SavedPercent()) + "%   Stars: " + stars + "/3");
            GUI.Label(new Rect(0, h * 0.55f, w, h * 0.08f), "Press R to restart");
        }
    }
}