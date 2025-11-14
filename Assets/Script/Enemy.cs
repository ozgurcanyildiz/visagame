using System;
using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected float health = 100f;

    [SerializeField] protected float moveSpeed = 3f;

    [SerializeField] protected float attackRange = 1.5f;

    [SerializeField] protected float attackCooldown = 1.5f;

    [SerializeField] protected GameObject deathEffectPrefab;
    [SerializeField] protected AudioClip deathSound;
    [SerializeField] protected Transform healthSquare;
    protected int puan_katsayisi = 10;

    private float maxHealth;
    private float initialHealthBarScaleX;

    private UIManager uiManager;
    protected Transform playerTarget;
    protected Rigidbody2D rb;
    protected bool canAttack = true;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0;
        }
        uiManager = FindObjectOfType<UIManager>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTarget = playerObject.transform;
        }
        else
        {
            Debug.LogError("EnemyBase: Sahnede 'Player' tag'ine sahip bir obje bulunamadı!");
        }

        maxHealth = health;
        if (healthSquare != null)
        {
            initialHealthBarScaleX = healthSquare.localScale.x;
        }
        else
        {
            Debug.LogWarning("EnemyBase: 'Health Square' referansı atanmamış!", this.gameObject);
        }
        UpdateHealthBar();
    }

    protected virtual void FixedUpdate()
    {
        if (playerTarget == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

        if (distanceToPlayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;

            if (canAttack)
            {
                PerformAttack();
            }
        }
        else
        {
            MoveTowardsPlayer();
        }

        RotateTowardsPlayer();
    }

    protected virtual void MoveTowardsPlayer()
    {
        Vector2 direction = (playerTarget.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    protected virtual void RotateTowardsPlayer()
    {
        Vector2 direction = (playerTarget.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }

    protected abstract void PerformAttack();

    protected virtual void ResetAttackCooldown()
    {
        canAttack = true;
    }
    public virtual void TakeDamage(float damage)
    {
        health -= damage;

        if (health < 0) health = 0;

        UpdateHealthBar();

        if (health <= 0)
        {
            Die();
        }
    }
    protected virtual void UpdateHealthBar()
    {
        if (healthSquare == null) return;

        float healthPercent = health / maxHealth;

        Vector3 newScale = healthSquare.localScale;

        newScale.x = initialHealthBarScaleX * healthPercent;

        healthSquare.localScale = newScale;
    }

    protected virtual void Die()
    {
        if (uiManager != null)
        {
            uiManager.AddScore(puan_katsayisi);
        }
        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f);
        }
        Destroy(gameObject);
    }
}