using UnityEngine;

public class AttackSlashEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer slashRenderer;
    [SerializeField] private float effectDuration = 0.08f;

    private void Awake()
    {
        if (slashRenderer == null)
            slashRenderer = GetComponent<SpriteRenderer>();

        if (slashRenderer != null)
            slashRenderer.enabled = false;
    }

    public void Play(bool facingLeft)
    {
        if (slashRenderer == null) return;

        CancelInvoke(nameof(Hide));

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (facingLeft ? -1f : 1f);
        transform.localScale = scale;

        slashRenderer.enabled = true;
        Invoke(nameof(Hide), effectDuration);
    }

    private void Hide()
    {
        if (slashRenderer != null)
            slashRenderer.enabled = false;
    }
}