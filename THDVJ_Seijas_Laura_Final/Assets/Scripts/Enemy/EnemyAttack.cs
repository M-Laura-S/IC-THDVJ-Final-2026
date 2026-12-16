
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public PlayerHealth playerHealth;

    public float attackRange = 1.2f;
    public float damageCooldown = 1f;

    private float lastAttackTime = -10f;

    void Update()
    {
        if (playerHealth == null) return;

        Vector3 difference =
            playerHealth.transform.position - transform.position;

        // Do not attack if the player is above the enemy.
        if (difference.y > 0.5f) return;

        // Check horizontal distance.
        difference.y = 0f;

        if (difference.sqrMagnitude <= attackRange * attackRange)
        {
            if (Time.time >= lastAttackTime + damageCooldown)
            {
                playerHealth.TakeDamage(1);
                lastAttackTime = Time.time;
            }
        }
    }
}
