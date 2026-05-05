using UnityEngine;

/// <summary>
/// Goal trigger placed near the maze exit.
/// </summary>
public class GoalController : MonoBehaviour
{
    private bool reached;

    private void OnTriggerEnter(Collider other)
    {
        if (reached || !other.CompareTag("Player")) return;

        reached = true;
        GameManager.Instance?.ExitReached();
    }
}
