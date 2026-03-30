using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float activeTime = 0.2f;

    [Header("References")]
    [SerializeField] private AttackSlashEffect slashEffect;

    private Collider2D hitboxCollider;
    private bool isAttacking;
    private PlayerAudioController audioController;

    private void Awake()
    {
        AttackHitbox hitbox = GetComponentInChildren<AttackHitbox>(true);

        if (hitbox != null)
            hitboxCollider = hitbox.GetComponent<Collider2D>();

        if (hitboxCollider != null)
            hitboxCollider.enabled = false;

        audioController = GetComponent<PlayerAudioController>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            DoAttack();
    }

    public void DoAttack()
    {
        if (isAttacking)
            return;

        if (hitboxCollider == null)
            return;

        isAttacking = true;
        hitboxCollider.enabled = true;
        audioController?.PlayHit();

        if (slashEffect != null)
        {
            bool facingLeft = transform.localScale.x < 0f;
            slashEffect.Play(facingLeft);
        }

        Invoke(nameof(DisableHitbox), activeTime);
    }

    private void DisableHitbox()
    {
        if (hitboxCollider != null)
            hitboxCollider.enabled = false;

        isAttacking = false;
    }
}