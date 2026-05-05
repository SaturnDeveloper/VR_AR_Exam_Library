using UnityEngine;
using UnityEngine.AI;

public class TeleportToTarget : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;

    public void Teleport(Vector3 pos)
    {
        agent.enabled = false;
        player.position = pos;
        agent.enabled = true;
    }
}