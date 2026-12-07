using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    // the Animator sits on the Visual child
    [SerializeField] private Animator animator;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // how fast over the floor? leave out up and down
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        animator.SetFloat("MoveSpeed", v.magnitude);
    }

    // PlayerMove calls this at the moment of the jump
    public void Jumped()
    {
        animator.SetTrigger("Jump");
    }
}
