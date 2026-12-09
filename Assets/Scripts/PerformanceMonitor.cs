using UnityEngine;

// Unumdorlikni tekshirish: ekranning o'ng yuqori burchagida FPS va kadr vaqti (ms) ko'rsatiladi.
// Sahnaga qo'lda qo'shish shart emas - o'yin boshlanganda o'zi yaratiladi.
// F1 tugmasi bilan yashirish/ko'rsatish mumkin.
public class PerformanceMonitor : MonoBehaviour
{
    public float updateInterval = 0.5f; // necha soniyada bir marta yangilanadi

    float timer;
    int frames;
    float fps;
    float ms;
    float minFps = float.MaxValue;
    bool visible = true;
    string label = "";
    GUIStyle style;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        // Mobil qurilmalarda kadr tezligini 60 ga cheklaymiz (batareya va qizish uchun)
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;

        if (FindObjectOfType<PerformanceMonitor>() != null) return;
        GameObject go = new GameObject("PerformanceMonitor");
        go.AddComponent<PerformanceMonitor>();
        DontDestroyOnLoad(go);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) visible = !visible;

        // Pauza yoki muharrir "qotishi"dan keyingi juda uzun kadrni hisobga olmaymiz,
        // aks holda Min FPS noto'g'ri (0) chiqadi
        if (Time.unscaledDeltaTime > 0.25f)
        {
            frames = 0;
            timer = 0f;
            return;
        }

        frames++;
        timer += Time.unscaledDeltaTime;
        if (timer >= updateInterval)
        {
            fps = frames / timer;
            ms = 1000f / Mathf.Max(fps, 0.0001f);
            if (Time.timeSinceLevelLoad > 2f) minFps = Mathf.Min(minFps, fps); // yuklanish vaqtini hisobga olmaymiz
            // Matn faqat shu yerda (0.5 s da bir) yaratiladi - har kadrda emas
            label = string.Format("FPS: {0:0}  ({1:0.0} ms)\nMin FPS: {2:0}", fps, ms,
                                  minFps == float.MaxValue ? fps : minFps);
            frames = 0;
            timer = 0f;
        }
    }

    void OnGUI()
    {
        if (!visible) return;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.LowerLeft };
        }
        style.normal.textColor = fps >= 55f ? Color.green : (fps >= 30f ? Color.yellow : Color.red);
        // Chap pastki burchak - boshqa UI elementlari bilan ustma-ust tushmaydi
        GUI.Label(new Rect(10, Screen.height - 60, 300, 50), label, style);
    }
}
