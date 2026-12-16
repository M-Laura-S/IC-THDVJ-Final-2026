
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;
    public CharacterStats stats;
    public Text healthText;

    private int currentHealth;
    private Vector3 spawnPosition;
    private CharacterController controller;
    private PlayerMovement movement;
    private Renderer[] playerRenderers;
    private bool isDead = false;

    private Color originalColor;
    private float flashDuration = 0.15f;

    void Start()
    {
        spawnPosition = transform.position;
        controller = GetComponent<CharacterController>();
        movement = GetComponent<PlayerMovement>();
        playerRenderers = GetComponentsInChildren<Renderer>();
        if (playerRenderers.Length > 0)
        {
            originalColor = playerRenderers[0].material.color;
        }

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
        StartCoroutine(DamageFlash());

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

        foreach (Renderer rend in playerRenderers)
        {
            rend.enabled = false;
        }

        Debug.Log("Player died! Press F1 to respawn.");
    }

    void Respawn()
    {
        transform.position = spawnPosition;
        currentHealth = maxHealth;
        isDead = false;

        foreach (Renderer rend in playerRenderers)
        {
            rend.enabled = true;
        }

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

    System.Collections.IEnumerator DamageFlash()
    {
        foreach (Renderer rend in playerRenderers)
        {
            rend.material.color = Color.red;
        }

        yield return new WaitForSeconds(flashDuration);

        foreach (Renderer rend in playerRenderers)
        {
            rend.material.color = originalColor;
        }
    }
}

