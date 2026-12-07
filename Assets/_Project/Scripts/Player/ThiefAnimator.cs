using UnityEngine;

// W09: same idea as PlayerAnimator, but the thief moves with a CharacterController
public class ThiefAnimator : MonoBehaviour
{
    // the Animator sits on the Visual child
    [SerializeField] private Animator animator;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // how fast over the floor? leave out up and down
        Vector3 v = controller.velocity;
        v.y = 0f;
        animator.SetFloat("MoveSpeed", v.magnitude);
    }

    // ThiefController calls this at the moment of the jump
    public void Jumped()
    {
        animator.SetTrigger("Jump");
    }

    // ThiefController calls this when a camera knocks the art off
    public void Hit()
    {
        animator.SetTrigger("Hit");
    }
}
