using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerHealth : MonoBehaviour
{
    [Header("HP")]
    [SerializeField] private int maxHP = 3;

    [Header("Invulnerability")]
    [SerializeField] private float invulnSeconds = 0.8f;
    [SerializeField] private Color hurtColor = Color.red;

    private int currentHP;
    private bool invulnerable;
    private bool dead;

    private SpriteRenderer sr;
    private Color originalColor;
    private PlayerController controller;
    private PlayerAudioController audioController;

    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;
    public bool IsDead => dead;

    public static event Action<int, int> OnHealthChanged;
    public static event Action OnPlayerDied;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        controller = GetComponent<PlayerController>();
        audioController = GetComponent<PlayerAudioController>();
        originalColor = sr.color;
        currentHP = maxHP;
        invulnerable = false;
        dead = false;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHP, maxHP);
    }

    public void TakeDamage(int damage)
    {
        if (dead)
            return;

        if (invulnerable)
            return;

        currentHP -= damage;
        currentHP = Mathf.Max(0, currentHP);

        audioController?.PlayDamage();
        OnHealthChanged?.Invoke(currentHP, maxHP);

        if (currentHP <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(InvulnerabilityRoutine());
    }

    public void Heal(int amount)
    {
        if (dead)
            return;

        if (amount <= 0)
            return;

        if (currentHP >= maxHP)
            return;

        currentHP += amount;
        currentHP = Mathf.Min(currentHP, maxHP);

        OnHealthChanged?.Invoke(currentHP, maxHP);
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        invulnerable = true;
        sr.color = hurtColor;

        yield return new WaitForSeconds(invulnSeconds);

        sr.color = originalColor;
        invulnerable = false;
    }

    private void Die()
    {
        if (dead)
            return;

        dead = true;
        audioController?.PlayDeath();

        if (controller != null)
            controller.StopMovement();

        OnPlayerDied?.Invoke();
    }
}