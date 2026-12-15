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

        resultText.text = message + "\nScore " + score + "\nBest " + best;
        gameObject.SetActive(true);   // the panel appears
    }

    // the Play again button calls this
    public void Restart()
    {
        // the Round stopped time: start it again first
        Time.timeScale = 1f;
        BackgroundMusic.Play();

        // load the scene we are in once more: a fresh round
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
