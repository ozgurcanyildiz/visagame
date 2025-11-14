using UnityEngine;

public class RangedEnemy : EnemyBase
{
    public GameObject enemyProjectilePrefab;

    public Transform firePoint;

    public float projectileSpeed = 10f;


    protected override void PerformAttack()
    {
        canAttack = false;

        Debug.Log("UZAK D�V�� SALDIRISI! (Ate� edildi)");

        if (enemyProjectilePrefab != null && firePoint != null)
        {
            GameObject projectile = Instantiate(enemyProjectilePrefab, firePoint.position, firePoint.rotation);
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

            Vector2 direction = (playerTarget.position - firePoint.position).normalized;
            rb.linearVelocity = direction * projectileSpeed;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            projectile.transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        Invoke("ResetAttackCooldown", attackCooldown);
    }

}