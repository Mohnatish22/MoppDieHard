using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ReflectableItem : MonoBehaviour
{
    [Header("Fall")]
    [SerializeField] private float fallSpeed = 2.5f;
    [SerializeField] private float despawnY = -10f;

    [Header("Launch")]
    [SerializeField] private float launchSpeed = 9f;
    [SerializeField] private float launchLifetime = 4f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    [Header("Ground")]
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private EnemySpawner ownerSpawner;

    private bool isFalling = true;
    private bool isLaunched = false;
    private Vector2 launchDirection = Vector2.zero;
    private float launchTimer = 0f;
    private bool notifiedSpawner = false;

    public void Init(EnemySpawner spawner)
    {
        ownerSpawner = spawner;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void FixedUpdate()
    {
        if (GameSessionState.IsGameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isLaunched)
        {
            rb.linearVelocity = launchDirection * launchSpeed;
            launchTimer += Time.fixedDeltaTime;

            if (launchTimer >= launchLifetime)
                Destroy(gameObject);

            return;
        }

        if (isFalling)
            rb.linearVelocity = new Vector2(0f, -fallSpeed);
        else
            rb.linearVelocity = Vector2.zero;

        if (transform.position.y < despawnY)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollider(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollider(collision.collider);
    }

    private void HandleCollider(Collider2D other)
    {
        if (other == null) return;

        if (GameSessionState.IsGameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (!isLaunched)
        {
            if (IsPlayerAttackHit(other))
            {
                LaunchFromPlayerAttack(other);
                return;
            }

            if (IsGround(other.gameObject.layer))
            {
                isFalling = false;
                rb.linearVelocity = Vector2.zero;
                return;
            }

            return;
        }

        if (IsPlayerOrPlayerChild(other))
            return;

        AlienHealth alienHealth = other.GetComponent<AlienHealth>() ?? other.GetComponentInParent<AlienHealth>();
        if (alienHealth != null)
        {
            alienHealth.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        FallingBarrel barrel = other.GetComponent<FallingBarrel>() ?? other.GetComponentInParent<FallingBarrel>();
        if (barrel != null)
        {
            barrel.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (IsGround(other.gameObject.layer))
        {
            Destroy(gameObject);
            return;
        }
    }

    private bool IsPlayerAttackHit(Collider2D other)
    {
        if (other.GetComponent<PlayerAttack>() != null) return true;
        if (other.GetComponentInParent<PlayerAttack>() != null) return true;

        Transform t = other.transform;
        while (t != null)
        {
            if (t.name == "Hitbox")
                return true;

            t = t.parent;
        }

        return false;
    }

    private void LaunchFromPlayerAttack(Collider2D other)
    {
        Transform player = null;

        PlayerAttack playerAttack = other.GetComponent<PlayerAttack>() ?? other.GetComponentInParent<PlayerAttack>();
        if (playerAttack != null)
            player = playerAttack.transform;
        else
            player = other.transform.root;

        Vector2 dir = ((Vector2)transform.position - (Vector2)player.position).normalized;

        if (dir.sqrMagnitude < 0.01f)
        {
            float x = player.localScale.x >= 0f ? 1f : -1f;
            dir = new Vector2(x, 0f);
        }

        isFalling = false;
        isLaunched = true;
        launchDirection = dir.normalized;
        launchTimer = 0f;
        rb.linearVelocity = launchDirection * launchSpeed;
    }

    private bool IsGround(int layer)
    {
        return (groundLayer.value & (1 << layer)) != 0;
    }

    private bool IsPlayerOrPlayerChild(Collider2D other)
    {
        if (other.CompareTag("Player")) return true;
        if (other.transform.root.CompareTag("Player")) return true;
        return false;
    }

    private void OnDestroy()
    {
        if (!notifiedSpawner && ownerSpawner != null)
        {
            notifiedSpawner = true;
            ownerSpawner.NotifyReflectableDestroyed();
        }
    }
}