
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TimerManager : MonoBehaviour
{
    public TMP_Text timerText;
    public float timeRemaining = 120f;

    private bool gameEnded = false;
    private ThiefController thief;   // teslim edilen eser sayısı için

    void Start()
    {
        Time.timeScale = 1f;
        timeRemaining = 120f;
        gameEnded = false;
        thief = FindFirstObjectByType<ThiefController>();

        timerText.text = "02:00";
    }

    void Update()
    {
        if (gameEnded)
        {
            if (Input.GetKeyDown(KeyCode.R)) Restart();
            return;
        }

        // bölüm bitti, sonraki sahne bekleniyor: süre artık işlemez
        if (thief != null && thief.hasEscaped) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            int minutes = Mathf.FloorToInt(timeRemaining / 60);
            int seconds = Mathf.FloorToInt(timeRemaining % 60);

            timerText.text = string.Format("{0:00}:{1:00}",
                minutes, seconds);
        }
        else
        {
            timeRemaining = 0;
            gameEnded = true;
            timerText.text = "00:00";

            Debug.Log("Süre Bitti!");

            BackgroundMusic.Stop();
            Time.timeScale = 0f;
            ShowEndScreen();
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Bitiş ekranı kodla kurulur: sahnede ayrıca panel gerekmez
    private void ShowEndScreen()
    {
        int delivered = thief != null ? thief.totalDeliveredArt : 0;

        // en iyi sonuç her bölüm için ayrı saklanır
        string key = "best_" + SceneManager.GetActiveScene().name;
        int best = Mathf.Max(delivered, PlayerPrefs.GetInt(key, 0));
        PlayerPrefs.SetInt(key, best);

        GameObject canvasObject = new GameObject("EndScreen", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        Image background = NewChild<Image>(canvasObject.transform, "Background");
        background.color = new Color(0f, 0f, 0f, 0.75f);
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        background.rectTransform.sizeDelta = Vector2.zero;

        NewText(canvasObject.transform, "Süre doldu!\nTeslim edilen eser: " + delivered + "\nEn iyi: " + best,
                new Vector2(0f, 120f), new Vector2(1200f, 320f), Color.white);

        Image buttonImage = NewChild<Image>(canvasObject.transform, "Restart");
        buttonImage.rectTransform.anchoredPosition = new Vector2(0f, -150f);
        buttonImage.rectTransform.sizeDelta = new Vector2(460f, 110f);
        buttonImage.gameObject.AddComponent<Button>().onClick.AddListener(Restart);
        NewText(buttonImage.transform, "Tekrar Oyna (R)", Vector2.zero, new Vector2(460f, 110f), Color.black);

        if (EventSystem.current == null)
            Debug.LogWarning("Sahnede EventSystem yok: buton çalışmaz, R tuşu kullanın.");
    }

    private T NewChild<T>(Transform parent, string childName) where T : Component
    {
        GameObject child = new GameObject(childName, typeof(RectTransform));
        child.transform.SetParent(parent, false);
        return child.AddComponent<T>();
    }

    private void NewText(Transform parent, string message, Vector2 position, Vector2 size, Color color)
    {
        TextMeshProUGUI text = NewChild<TextMeshProUGUI>(parent, "Text");
        text.font = timerText.font;
        text.text = message;
        text.fontSize = 56f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.raycastTarget = false;
        text.rectTransform.anchoredPosition = position;
        text.rectTransform.sizeDelta = size;
    }
}
