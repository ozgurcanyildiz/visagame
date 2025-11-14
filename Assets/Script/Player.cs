using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    public GameObject projectilePrefab;

    public Transform firePoint;
    [SerializeField] protected AudioClip shotSound;
    public Slider healthSlider;

    public TextMeshProUGUI healthText;

    public float projectileSpeed = 20f;

    public float maxHealth = 100f;
    private float currentHealth;

    private Camera mainCamera;
    private UIManager uiManager;

    void Start()
    {
        mainCamera = Camera.main;

        currentHealth = maxHealth;
        UpdateHealthUI();
        uiManager = FindObjectOfType<UIManager>();
    }

    void Update()
    {
        if (Mouse.current == null) return;
        AimAtMouse();
        HandleShooting();
    }

    private void AimAtMouse()
    {
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);
        mousePosition.z = 0;
        Vector2 direction = ((Vector2)mousePosition - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void HandleShooting()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Fire();
        }
    }
    private void Fire()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("PlayerController: Projectile Prefab veya Fire Point atanmamış.");
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        AudioSource.PlayClipAtPoint(shotSound, transform.position, 1f);

        if (rb != null)
        {
            rb.linearVelocity = transform.up * projectileSpeed;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth / maxHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"{currentHealth} / {maxHealth}";
        }
    }

    private void Die()
    {
        Debug.Log("OYUNCU ÖLDÜ!");
        Time.timeScale = 0f;
        if (uiManager != null)
        {
            uiManager.ShowDeathScreen();
        }
    }
}