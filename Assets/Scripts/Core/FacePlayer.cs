using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FacePlayer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private bool faceRightByDefault = true;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (GameSessionState.IsGameOver) return;
        if (player == null) return;

        bool playerIsRight = player.position.x > transform.position.x;

        if (faceRightByDefault)
            sr.flipX = !playerIsRight;
        else
            sr.flipX = playerIsRight;
    }
}