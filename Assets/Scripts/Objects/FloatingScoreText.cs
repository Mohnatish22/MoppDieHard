using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
[RequireComponent(typeof(MeshRenderer))]
public class FloatingScoreText : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float lifetime = 0.8f;
    [SerializeField] private string sortingLayerName = "Entities";
    [SerializeField] private int sortingOrder = 100;

    private TextMeshPro textMesh;
    private MeshRenderer meshRenderer;
    private Color baseColor;
    private float timer;

    private void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
        meshRenderer = GetComponent<MeshRenderer>();

        if (textMesh != null)
            baseColor = textMesh.color;

        if (meshRenderer != null)
        {
            meshRenderer.sortingLayerName = sortingLayerName;
            meshRenderer.sortingOrder = sortingOrder;
        }
    }

    public void Setup(int score)
    {
        if (textMesh != null)
            textMesh.text = "+" + score;

        timer = lifetime;
    }

    private void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        timer -= Time.deltaTime;

        if (textMesh != null)
        {
            Color color = baseColor;
            color.a = Mathf.Clamp01(timer / lifetime);
            textMesh.color = color;
        }

        if (timer <= 0f)
            Destroy(gameObject);
    }
}