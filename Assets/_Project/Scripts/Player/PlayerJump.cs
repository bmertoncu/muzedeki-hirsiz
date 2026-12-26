using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 5f;

    // Which layers count as ground: set it to Ground in the Inspector
    [SerializeField] private LayerMask groundLayers;

    private Rigidbody rb;
    private InputAction jumpAction;
    private PlayerAnimator anim;   // W09: shows the jump

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<PlayerAnimator>();
        if (InputSystem.actions != null)
        {
            jumpAction = InputSystem.actions.FindAction("Jump");
        }
    }

    void Update()
    {
        // Only in the frame Space / South button goes down
        bool pressed = jumpAction != null
            ? jumpAction.WasPressedThisFrame()
            : (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);

        if (!pressed) return;
        if (rb == null) return;
        if (!IsGrounded()) return;   // No jumping in the air

        // One short kick upwards
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        if (anim != null) anim.Jumped();
    }

    // Is there Ground right under our feet?
    bool IsGrounded()
    {
        // From our middle, 1.1 m down: half our height + 0.1
        return Physics.Raycast(transform.position, Vector3.down,
                               1.1f, groundLayers);
    }
}
