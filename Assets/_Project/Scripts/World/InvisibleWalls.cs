using UnityEngine;
using UnityEngine.SceneManagement;

// Duvarların üstüne görünmez çarpışma ekler: fırlayan eser dışarı kaçamaz.
// Görünen duvar aynı kalır. Sahneye eklemek gerekmez, her sahne açılışında kendisi çalışır.
public static class InvisibleWalls
{
    private const float ExtraHeight = 8f;      // duvarın üstüne eklenen metre
    private const int IgnoreRaycastLayer = 2;  // kamera bu katmanı engel saymaz

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= AddWalls;
        SceneManager.sceneLoaded += AddWalls;
    }

    private static void AddWalls(Scene scene, LoadSceneMode mode)
    {
        foreach (BoxCollider wall in Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
        {
            // bolum sahnelerindeki duvar adları: Duvar_..., Bolme_..., Muze_Bolme_...
            if (!wall.name.StartsWith("Duvar_") && !wall.name.Contains("Bolme")) continue;

            GameObject top = new GameObject("InvisibleWall");
            top.layer = IgnoreRaycastLayer;
            top.transform.SetParent(wall.transform, false);

            // duvar ölçeklendirilmiş: metreyi duvarın kendi birimine çevir
            float extra = ExtraHeight / wall.transform.lossyScale.y;
            float wallBottom = wall.center.y - wall.size.y / 2f;

            // tek parça: duvarın dibinden başlar. Arada ek yeri olursa eser oraya sıkışabiliyor
            float height = wall.size.y + extra;

            BoxCollider box = top.AddComponent<BoxCollider>();
            box.center = new Vector3(wall.center.x, wallBottom + height / 2f, wall.center.z);
            box.size = new Vector3(wall.size.x, height, wall.size.z);
        }
    }
}
