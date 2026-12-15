
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ArtifactCounter : MonoBehaviour
{
    public static int TotalCollectedAcrossLevels { get; private set; }
    public static int TotalArtifactsAcrossLevels { get; private set; }

    [Header("Artifact Counter")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private int totalArtifacts = 3;

    private int collectedArtifacts = 0;
    private bool registeredInTotals = false;

    public int CollectedArtifacts => collectedArtifacts;
    public int TotalArtifacts => totalArtifacts;

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "bolum-1")
        {
            TotalCollectedAcrossLevels = 0;
            TotalArtifactsAcrossLevels = 0;
        }

        if (!registeredInTotals)
        {
            TotalArtifactsAcrossLevels += totalArtifacts;
            registeredInTotals = true;
        }

        UpdateCounter();
    }

    public void CollectArtifact()
    {
        if (collectedArtifacts >= totalArtifacts)
            return;

        collectedArtifacts++;
        TotalCollectedAcrossLevels++;

        UpdateCounter();

        Debug.Log("Collected Artifacts: " + collectedArtifacts);
    }

    public static void RemoveCurrentLevelFromTotals(ArtifactCounter current)
    {
        if (current == null || !current.registeredInTotals) return;

        TotalCollectedAcrossLevels = Mathf.Max(0, TotalCollectedAcrossLevels - current.collectedArtifacts);
        TotalArtifactsAcrossLevels = Mathf.Max(0, TotalArtifactsAcrossLevels - current.totalArtifacts);
        current.registeredInTotals = false;
    }

    private void UpdateCounter()
    {
        counterText.text = "Eserler: " +
                           collectedArtifacts + "/" +
                           totalArtifacts;
    }
}
