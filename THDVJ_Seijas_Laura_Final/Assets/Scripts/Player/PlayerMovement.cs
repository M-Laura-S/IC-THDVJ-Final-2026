
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 6f;
    public float jumpHeight = 2f;
    public float gravity = -20f;

    private CharacterController controller;
    private float verticalVelocity;

    public CharacterStats stats;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (stats != null)
        {
            speed = stats.movementSpeed;
            jumpHeight = stats.jumpHeight;
        }
    }

    void Update()
    {
        // Horizontal movement
        float horizontal = Input.GetAxisRaw("Horizontal");

        Vector3 direction = new Vector3(horizontal, 0f, 0f);
        direction = direction.normalized;

        Vector3 movement = direction * speed;

        // Gravity and jumping
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0)
            {
                verticalVelocity = -2f;
            }

            if (Input.GetButtonDown("Jump"))
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;

        movement.y = verticalVelocity;

        // Apply movement
        controller.Move(movement * Time.deltaTime);
    }

    public bool IsFalling()
    {
        return verticalVelocity < 0f;
    }

    public void Bounce()
    {
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    public void ResetMovement()
    {
        verticalVelocity = 0f;
    }
}
