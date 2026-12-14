
using UnityEngine;
using TMPro;

public class ArtifactCounter : MonoBehaviour
{
    [Header("Artifact Counter")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private int totalArtifacts = 3;

    private int collectedArtifacts = 0;

    void Start()
    {
        UpdateCounter();
    }

    public void CollectArtifact()
    {
        if (collectedArtifacts >= totalArtifacts)
            return;

        collectedArtifacts++;

        UpdateCounter();

        Debug.Log("Collected Artifacts: " + collectedArtifacts);
    }

    private void UpdateCounter()
    {
        counterText.text = "Eserler: " +
                           collectedArtifacts + "/" +
                           totalArtifacts;
    }
}
