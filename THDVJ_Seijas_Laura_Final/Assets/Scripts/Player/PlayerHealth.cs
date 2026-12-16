
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;
    public Text healthText;

    private int currentHealth;
    private Vector3 spawnPosition;
    private CharacterController controller;
    private PlayerMovement movement;
    private bool isDead = false;

    public CharacterStats stats;

    void Start()
    {
        spawnPosition = transform.position;
        controller = GetComponent<CharacterController>();
        movement = GetComponent<PlayerMovement>();

        if (stats != null)
        {
            maxHealth = stats.maxHealth;
        }

        currentHealth = maxHealth;
        UpdateUI();
    }

    void Update()
    {
        if (isDead && Input.GetKeyDown(KeyCode.F1))
        {
            Respawn();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        controller.enabled = false;
        movement.enabled = false;

        Debug.Log("Player died! Press F1 to respawn.");
    }

    void Respawn()
    {
        transform.position = spawnPosition;

        currentHealth = maxHealth;
        isDead = false;

        movement.enabled = true;
        movement.ResetMovement();

        controller.enabled = true;

        UpdateUI();
    }

    void UpdateUI()
    {
        if (healthText != null)
        {
            healthText.text = "Lives: " + currentHealth;
        }
    }
}
