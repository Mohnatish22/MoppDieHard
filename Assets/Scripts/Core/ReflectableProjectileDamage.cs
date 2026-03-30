using UnityEngine;

public class ReflectableProjectileDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            return;

        IDamageable damageable = other.GetComponent<IDamageable>();

        if (damageable == null)
            damageable = other.GetComponentInParent<IDamageable>();

        if (damageable == null)
            return;

        damageable.TakeDamage(damage, true);
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            return;

        IDamageable damageable = collision.collider.GetComponent<IDamageable>();

        if (damageable == null)
            damageable = collision.collider.GetComponentInParent<IDamageable>();

        if (damageable == null)
            return;

        damageable.TakeDamage(damage, true);
        Destroy(gameObject);
    }
}