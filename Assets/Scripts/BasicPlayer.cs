using UnityEngine;
using UnityEngine.InputSystem;

public class BasicPlayer : MonoBehaviour
{
    public float speed = 10;
    public float jumpPower = 12;

    [Header("Ground check")]
    public LayerMask groundLayer;          // set this in the Inspector

    private Rigidbody2D rb;
    private float moveX;
    private bool jumpRequested;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Application.targetFrameRate = 60;
        if (rb == null)
        {
            Debug.Log("can't find the rigidbody on the player gameobject");
        }
    }

    private bool IsGrounded()
    {
        if (rb == null) return false;

        // true only when something on the ground layer is holding the player up from below,
        // so stairs the player is passing through don't count
        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(groundLayer);
        filter.SetNormalAngle(45f, 135f);   // 90 degrees = pointing straight up

        return rb.IsTouching(filter);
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
