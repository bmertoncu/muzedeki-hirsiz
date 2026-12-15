using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    // the big text in the middle of the panel
    [SerializeField] private TMP_Text resultText;

    // each game keeps its own best score under this name
    [SerializeField] private string bestKey = "best";

    // the Round calls this when the round ends
    public void Show(string message, int score)
    {
        // the best score is kept on this computer
        int best = PlayerPrefs.GetInt(bestKey, 0);
        if (score > best) best = score;
        PlayerPrefs.SetInt(bestKey, best);

        ArtifactCounter counter = FindFirstObjectByType<ArtifactCounter>();
        string artifactLine = string.Empty;

        if (counter != null)
        {
            int collected = ArtifactCounter.TotalArtifactsAcrossLevels > counter.TotalArtifacts
                ? ArtifactCounter.TotalCollectedAcrossLevels
                : counter.CollectedArtifacts;
            int total = ArtifactCounter.TotalArtifactsAcrossLevels > counter.TotalArtifacts
                ? ArtifactCounter.TotalArtifactsAcrossLevels
                : counter.TotalArtifacts;

            artifactLine = $"\n{collected} / {total} eser topladınız";
        }

        resultText.text = $"{message}{artifactLine}\nSkor: {score}\nEn İyi: {best}";
        gameObject.SetActive(true);   // the panel appears
    }

    // the Play again button calls this
    public void Restart()
    {
        ArtifactCounter.RemoveCurrentLevelFromTotals(FindFirstObjectByType<ArtifactCounter>());

        // the Round stopped time: start it again first
        Time.timeScale = 1f;
        BackgroundMusic.Play();

        // load the scene we are in once more: a fresh round
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
