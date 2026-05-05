using System.Collections;
using UnityEngine;

/// <summary>
/// Controls a simple 3-icon health bar and temporary invincibility.
/// Assign icons from left to right in the inspector.
/// </summary>
public class HealthBarController : MonoBehaviour
{
    [SerializeField] private GameObject[] healthIcons;
    [SerializeField] private float invincibleSeconds = 3f;

    private int currentHealth;
    private bool invincible;

    public bool IsInvincible => invincible;

    private void Awake()
    {
        ResetHealth();
    }

    public void ResetHealth()
    {
        currentHealth = healthIcons != null ? healthIcons.Length : 0;
        invincible = false;

        if (healthIcons == null) return;
        foreach (GameObject icon in healthIcons)
        {
            if (icon != null) icon.SetActive(true);
        }
    }

    public bool TakeDamage()
    {
        if (invincible) return currentHealth > 0;

        currentHealth = Mathf.Max(0, currentHealth - 1);

        if (healthIcons != null && currentHealth < healthIcons.Length && healthIcons[currentHealth] != null)
        {
            healthIcons[currentHealth].SetActive(false);
        }

        if (currentHealth > 0)
        {
            StartCoroutine(InvincibilityRoutine());
            return true;
        }

        return false;
    }

    private IEnumerator InvincibilityRoutine()
    {
        invincible = true;
        yield return new WaitForSeconds(invincibleSeconds);
        invincible = false;
    }
}
