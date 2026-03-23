using UnityEngine;
using System.Collections;

public class HitEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashTime = 0.05f;
    [SerializeField] private float scalePunch = 1.08f;

    private Color originalColor;
    private Coroutine routine;

    private void Awake()
    {
        if (sr == null)
            sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            originalColor = sr.color;
    }

    public void PlayHit()
    {
        if (sr == null) return;

        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        Vector3 baseScale = transform.localScale;

        sr.color = flashColor;
        transform.localScale = baseScale * scalePunch;

        yield return new WaitForSeconds(flashTime);

        sr.color = originalColor;
        transform.localScale = baseScale;
        routine = null;
    }
}