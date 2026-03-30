using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            return;

        AlienHealth alienHealth = other.GetComponent<AlienHealth>() ?? other.GetComponentInParent<AlienHealth>();
        if (alienHealth != null)
        {
            alienHealth.TakeDamage(damage, false);
            return;
        }

        FallingBarrel barrel = other.GetComponent<FallingBarrel>() ?? other.GetComponentInParent<FallingBarrel>();
        if (barrel != null)
        {
            barrel.TakeDamage(damage, false);
            return;
        }
    }
}