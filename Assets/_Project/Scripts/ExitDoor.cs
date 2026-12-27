
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    [Header("Bölüm Geçişi")]
    [SerializeField] private string nextSceneName = "bolum-2";
    [SerializeField] private float delayBeforeNextScene = 1.5f;
    [SerializeField] private Round round;

    [Header("W10: Teslim Kutlaması")]
    [SerializeField] private ParticleSystem burstPrefab;
    [SerializeField] private Popup popupPrefab;

    [Header("Kazanma Baloncuk Efekti")]
    [SerializeField] private ParticleSystem winBubbles;

    private bool levelFinished = false;

    // Kazanma baloncuklarını çalıştırır.
    // Oyun dursa bile efekt devam eder.
    private void PlayWinBubbles()
    {
        if (winBubbles != null)
        {
            var main = winBubbles.main;
            main.useUnscaledTime = true;

            winBubbles.Clear();
            winBubbles.Play();
        }
        else
        {
            Debug.LogWarning("WinBubbles referansı atanmamış!");
        }
    }

    // Eser teslim kutlaması
    private void Celebrate(ArtPiece art)
    {
        Vector3 spot = art.transform.position;

        int points = art.TryGetComponent<EsyaOzellikleri>(
            out var esya
        ) ? esya.agirlik : 1;

        if (burstPrefab != null)
        {
            Instantiate(burstPrefab, spot, Quaternion.identity);
        }

        if (popupPrefab != null)
        {
            Popup popup = Instantiate(
                popupPrefab,
                spot,
                Quaternion.identity
            );

            popup.Show(round != null ? "+" + points : "+1");
        }
    }

    // Eser teslim edildiğinde sayacı artırır.
    private void CountDeliveredArtifact()
    {
        ArtifactCounter counter =
            FindFirstObjectByType<ArtifactCounter>();

        if (counter != null)
        {
            counter.CollectArtifact();
            Debug.Log("Eser başarıyla teslim edildi ve sayıldı.");
        }
        else
        {
            Debug.LogWarning("ArtifactCounter bulunamadı!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (levelFinished) return;

        // 1. ThiefController sistemi
        if (other.TryGetComponent<ThiefController>(out var thief))
        {
            if (thief.IsCarrying())
            {
                ArtPiece art = thief.HandOverArt();

                if (art != null)
                {
                    CountDeliveredArtifact();
                    Celebrate(art);

                    if (round != null)
                    {
                        int points = art.TryGetComponent<EsyaOzellikleri>(
                            out var esya
                        ) ? esya.agirlik : 1;

                        round.AddPoints(points);
                    }

                    Destroy(art.gameObject);
                }

                // Bütün eserler teslim edildi mi?
                if (thief.totalDeliveredArt >= thief.totalArtInLevel)
                {
                    thief.hasEscaped = true;
                    levelFinished = true;

                    PlayWinBubbles();

                    Debug.Log(
                        "<color=green>[MÜZEDEKİ HIRSIZ] " +
                        "TEBRİKLER! TÜM ESERLERİ TESLİM ETTİNİZ!</color>"
                    );

                    if (round != null)
                    {
                        round.EndRound("Kaçtın!");
                    }

                    TriggerNextLevel();
                }
                else
                {
                    Debug.Log(
                        $"[Müze Çıkışı] Kalan eserler: " +
                        $"{thief.totalArtInLevel - thief.totalDeliveredArt}"
                    );
                }
            }
        }

        // 2. PlayerMove sistemi
        else if (other.TryGetComponent<PlayerMove>(out var pm))
        {
            if (pm.IsCarrying())
            {
                ArtPiece art = pm.HandOverArt();

                if (art != null)
                {
                    CountDeliveredArtifact();
                    Celebrate(art);

                    if (round != null)
                    {
                        int points = art.TryGetComponent<EsyaOzellikleri>(
                            out var esya
                        ) ? esya.agirlik : 1;

                        round.AddPoints(points);
                    }

                    Destroy(art.gameObject);
                }

                // Bütün eserler teslim edildi mi?
                if (pm.totalDeliveredArt >= pm.totalArtInLevel)
                {
                    pm.hasEscaped = true;
                    levelFinished = true;

                    PlayWinBubbles();

                    Debug.Log(
                        "<color=green>[MÜZEDEKİ HIRSIZ] " +
                        "TEBRİKLER! TÜM ESERLERİ TESLİM ETTİNİZ!</color>"
                    );

                    if (round != null)
                    {
                        round.EndRound("Kaçtın!");
                    }

                    TriggerNextLevel();
                }
                else
                {
                    Debug.Log(
                        $"[Müze Çıkışı] Kalan eserler: " +
                        $"{pm.totalArtInLevel - pm.totalDeliveredArt}"
                    );
                }
            }
        }
    }

    private void TriggerNextLevel()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            Debug.Log(
                $"[Müze Çıkışı] {delayBeforeNextScene} saniye içinde " +
                $"{nextSceneName} sahnesine geçiliyor..."
            );

            Invoke(nameof(LoadNextLevel), delayBeforeNextScene);
        }
        else
        {
            BackgroundMusic.Stop();
        }
    }

    private void LoadNextLevel()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
