using UnityEngine;

public class MeleeEnemy : EnemyBase
{
    public float meleeDamage = 10f;
    protected override void PerformAttack()
    {
        canAttack = false;

        Player player = playerTarget.GetComponent<Player>();

        if (player != null)
        {
            player.TakeDamage(meleeDamage);
        }
        else
        {
            Debug.LogWarning("MeleeEnemy: Oyuncuda 'Player' script'i bulunamadý!");
        }

        Invoke("ResetAttackCooldown", attackCooldown);
    }
}