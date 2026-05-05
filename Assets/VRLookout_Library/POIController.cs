using UnityEngine;
using UnityEngine.AI;

public class POIController : MonoBehaviour
{
    public GameObject mediaSphere;
    public Transform player;
    public NavMeshAgent agent;

    private bool active = false;

    public void Activate()
    {
        active = !active;

        if (active)
        {
            mediaSphere.SetActive(true);
            agent.SetDestination(transform.position);

            // Kamera in Sphere setzen
            player.position = mediaSphere.transform.position;
        }
        else
        {
            mediaSphere.SetActive(false);
        }
    }
}