using UnityEngine;

public class FacePlayer : MonoBehaviour
{
    [SerializeField] private bool faceRightWhenTargetIsRight = true;

    private Transform target;
    private Vector3 initialScale;

    private void Awake()
    {
        initialScale = transform.localScale;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void Update()
    {
        if (target == null)
            return;

        Vector3 scale = initialScale;
        float absX = Mathf.Abs(initialScale.x);

        bool targetIsRight = target.position.x > transform.position.x;

        if (faceRightWhenTargetIsRight)
            scale.x = targetIsRight ? absX : -absX;
        else
            scale.x = targetIsRight ? -absX : absX;

        transform.localScale = scale;
    }
}