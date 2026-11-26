using UnityEngine;
using UnityEngine.InputSystem;

public class BasicPlayer : MonoBehaviour
{
    public float speed = 10;
    public float jumpPower = 12;

    [Header("Ground check")]
    public LayerMask groundLayer;          // set this in the Inspector
    public float groundCheckDistance = 0.1f;

    private Rigidbody2D rb;
    private Collider2D col;
    private float moveX;
    private bool jumpRequested;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        Application.targetFrameRate = 60;
        if (rb == null)
        {
            Debug.Log("can't find the rigidbody on the player gameobject");
        }
        if (col == null)
        {
            Debug.Log("can't find a collider on the player gameobject");
        }
    }

    private bool IsGrounded()
    {
        if (col == null) return false;

        Bounds b = col.bounds;

        // start just below the player's own collider so the ray never hits the player
        Vector2 origin = new Vector2(b.center.x, b.min.y - 0.01f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundCheckDistance, groundLayer);

        Debug.DrawRay(origin, Vector2.down * groundCheckDistance, hit.collider != null ? Color.green : Color.red);
        return hit.collider != null;
    }

    private void Update()
    {
        var key = Keyboard.current;
        if (key == null) return;

        if (key.aKey.IsPressed()) moveX = -1;
        else if (key.dKey.IsPressed()) moveX = 1;
        else moveX = 0;

        if (key.spaceKey.wasPressedThisFrame && IsGrounded())
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        rb.AddForce(new Vector2(moveX * speed, 0), ForceMode2D.Force);

        if (jumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);  // use rb.velocity on older Unity
            jumpRequested = false;
        }
    }
}
