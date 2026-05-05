using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public int maxHealth = 3;
    private int current;

    void Start()
    {
        current = maxHealth;
    }

    public void TakeDamage()
    {
        current--;

        if (current <= 0)
        {
            Debug.Log("Game Over");
        }
    }
}