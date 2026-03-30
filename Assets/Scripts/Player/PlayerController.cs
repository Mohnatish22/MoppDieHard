using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private float inputX;
    private float inputY;
    private PlayerAudioController audioController;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        audioController = GetComponent<PlayerAudioController>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        inputY = Input.GetAxisRaw("Vertical");

        if (inputX != 0)
            sr.flipX = inputX < 0;

        audioController?.SetMoving(inputX != 0f || inputY != 0f);
    }

    private void FixedUpdate()
    {
        Vector2 move = new Vector2(inputX, inputY).normalized;
        rb.linearVelocity = move * moveSpeed;
    }

    public void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
        audioController?.SetMoving(false);
        enabled = false;
    }
}