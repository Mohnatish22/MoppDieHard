using UnityEngine;

public class EnemyTouchDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitCooldown = 0.8f;
    [SerializeField] private LayerMask playerLayer;

    private float lastHitTime;

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision.collider);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            return;

        if (Time.time - lastHitTime < hitCooldown)
            return;

        if ((playerLayer.value & (1 << other.gameObject.layer)) == 0)
            return;

        PlayerHealth player = other.GetComponent<PlayerHealth>();

        if (player == null)
            return;

        player.TakeDamage(damage);
        lastHitTime = Time.time;
    }
}