using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Distance-based enemy movement. Chases the player inside monitoring distance.
/// Can also be destroyed via gaze/EventTrigger by calling Collect().
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float monitoringDistance = 8f;
    [SerializeField] private float attackDistance = 1.2f;
    [SerializeField] private AudioSource hitSound;

    private NavMeshAgent agent;
    private bool collected;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (player == null && GameManager.Instance != null)
        {
            player = GameManager.Instance.Player;
        }
    }

    private void Update()
    {
        if (collected || player == null || GameManager.Instance == null || !GameManager.Instance.GameRunning)
        {
            if (agent.enabled) agent.isStopped = true;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= monitoringDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
        }

        if (distance <= attackDistance)
        {
            GameManager.Instance.PlayerHit();
        }
    }

    public void SetPlayer(Transform newPlayer)
    {
        player = newPlayer;
    }

    public void Collect()
    {
        if (collected) return;
        collected = true;

        if (hitSound != null)
        {
            hitSound.transform.SetParent(null);
            hitSound.Play();
            Destroy(hitSound.gameObject, hitSound.clip != null ? hitSound.clip.length : 1f);
        }

        Destroy(gameObject);
    }
}
