using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    // the Round keeps the score now
    [SerializeField] private Round round;

    // W10: a sound, a burst of particles, a rising "+3"
    [SerializeField] private AudioClip deliverSound;
    [SerializeField] private ParticleSystem burstPrefab;
    [SerializeField] private Popup popupPrefab;

    private AudioSource speaker;

    void Start()
    {
        speaker = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Who? the courier, carrying cargo
        PlayerCarry carry = other.GetComponent<PlayerCarry>();
        if (carry == null) return;
        if (!carry.IsCarrying()) return;

        // Act: take the cargo, pay its points
        Cargo cargo = carry.HandOver();
        int points = cargo.Points();
        round.AddPoints(points);

        // W10: celebrate where the cargo is
        Vector3 spot = cargo.transform.position;
        if (speaker != null && deliverSound != null) speaker.PlayOneShot(deliverSound);
        if (burstPrefab != null) Instantiate(burstPrefab, spot, Quaternion.identity);
        if (popupPrefab != null)
        {
            Popup popup = Instantiate(popupPrefab, spot, Quaternion.identity);
            popup.Show("+" + points);
        }

        Destroy(cargo.gameObject);
    }
}
