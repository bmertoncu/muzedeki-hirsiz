
using UnityEngine;

public class ArtPiece : MonoBehaviour
{
    private Rigidbody rb;
    private Collider solidCollider;
    private Collider pickupTrigger;
    private float canPickUpAt;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        solidCollider = GetComponent<BoxCollider>();
        pickupTrigger = GetComponent<SphereCollider>();
    }

    private const float StuckHeight = 3.5f; // bundan yüksekte kalan esere ulaşılamaz
    private Vector3 dropPoint;              // bırakıldığı yer (kafanın üstü)

    public bool CanBePickedUp()
    {
        return Time.time >= canPickUpAt;
    }

    public void PickUp(Transform carryPoint)
    {
        CancelInvoke(nameof(Unstick));

        if (rb != null)
            rb.isKinematic = true;

        if (solidCollider != null)
            solidCollider.enabled = false;

        if (pickupTrigger != null)
            pickupTrigger.enabled = false;

        if (TryGetComponent<Bobber>(out var bobber))
            bobber.enabled = false;

        transform.SetParent(carryPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Drop()
    {
        dropPoint = transform.position;
        transform.SetParent(null);

        if (solidCollider != null)
            solidCollider.enabled = true;

        if (pickupTrigger != null)
            pickupTrigger.enabled = true;

        if (rb != null)
        {
            rb.isKinematic = false;

            Vector3 push = -transform.forward + Vector3.up * 1.5f;
            rb.AddForce(push * 4f, ForceMode.Impulse);
        }

        // Eserin tekrar hemen alınmasını engeller.
        canPickUpAt = Time.time + 0.6f;

        // 2 saniye sonra hâlâ yukarıdaysa (duvar üstü vb.) yere indir
        Invoke(nameof(Unstick), 2f);
    }

    private void Unstick()
    {
        if (rb == null || transform.position.y <= StuckHeight) return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = new Vector3(dropPoint.x, 1.5f, dropPoint.z);
        transform.position = rb.position;
    }
}
