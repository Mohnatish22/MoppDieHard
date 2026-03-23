using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private Vector3 originalLocalPos;
    private float shakeTime;
    private float shakeStrength;

    private void Awake()
    {
        Instance = this;
        originalLocalPos = transform.localPosition;
    }

    private void Update()
    {
        if (shakeTime > 0f)
        {
            shakeTime -= Time.deltaTime;
            transform.localPosition = originalLocalPos + (Vector3)Random.insideUnitCircle * shakeStrength;

            if (shakeTime <= 0f)
                transform.localPosition = originalLocalPos;
        }
    }

    public void Shake(float duration, float strength)
    {
        shakeTime = duration;
        shakeStrength = strength;
    }
}