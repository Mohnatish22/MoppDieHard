using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class FallingBarrel : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] private int hp = 1;

    [Header("Fall")]
    [SerializeField] private float fallSpeed = 3f;
    [SerializeField] private float despawnY = -10f;

    [Header("Ground")]
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private bool isFalling = true;
    private HitEffect hitEffect;
    private ScoreValue scoreValue;
    private bool dead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        hitEffect = GetComponent<HitEffect>();
        scoreValue = GetComponent<ScoreValue>();

        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        if (boxCollider != null)
            boxCollider.isTrigger = false;
    }

    private void OnEnable()
    {
        isFalling = GameSessionState.IsSessionActive && !GameSessionState.IsGameOver;
        dead = false;
    }

    private void FixedUpdate()
    {
        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
        {
            isFalling = false;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isFalling)
            rb.linearVelocity = new Vector2(0f, -fallSpeed);
        else
            rb.linearVelocity = Vector2.zero;

        if (transform.position.y < despawnY)
            Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (IsInLayerMask(collision.gameObject.layer, groundLayer))
        {
            isFalling = false;
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, false);
    }

    public void TakeDamage(int damage, bool fromReflectable)
    {
        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            return;

        if (dead)
            return;

        hp -= damage;

        if (hitEffect != null)
            hitEffect.PlayHit();

        if (hp <= 0)
        {
            dead = true;

            if (scoreValue != null)
                scoreValue.AwardScore(fromReflectable, transform.position);

            Destroy(gameObject, 0.08f);
        }
    }

    private void OnDisable()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private bool IsInLayerMask(int layer, LayerMask mask)
    {
        return (mask.value & (1 << layer)) != 0;
    }
}