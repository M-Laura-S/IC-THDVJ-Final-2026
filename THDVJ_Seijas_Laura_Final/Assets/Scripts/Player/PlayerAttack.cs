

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
        if (hit.collider.CompareTag("Enemy"))
        {
            Debug.Log("Player collided with Enemy");

            Vector3 direction = (
                transform.position - hit.collider.transform.position
            ).normalized;

            float dot = Vector3.Dot(direction, Vector3.up);

            Debug.Log("Dot Product: " + dot);

            if (playerMovement.IsFalling() && dot > 0.2f)
            {
                EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();

                if (enemy != null)
                {
                    Debug.Log("STOMP SUCCESS!");

                    enemy.TakeDamage(1);
                    playerMovement.Bounce();
                }
            }
        }
    }
}


