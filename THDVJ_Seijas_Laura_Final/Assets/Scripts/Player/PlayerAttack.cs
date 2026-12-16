



using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!hit.collider.CompareTag("Enemy")) return;

        // Only attack when landing on the enemy from above.
        if (!playerMovement.IsFalling() || hit.normal.y < 0.5f)
        {
            return;
        }

        EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(1);
            playerMovement.Bounce();
        }
    }
}




