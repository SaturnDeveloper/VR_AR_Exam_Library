using UnityEngine;

/// <summary>
/// Collectable item for gaze click or trigger collection.
/// Can be called from an EventTrigger PointerClick event.
/// </summary>
public class Collectable : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private int scoreValue = 1;
    [SerializeField] private AudioSource collectSound;
    [SerializeField] private bool destroyOnCollect = true;

    private bool collected;

    public void SetPlayer(Transform newPlayer)
    {
        player = newPlayer;
    }

    public void Collect()
    {
        if (collected) return;
        collected = true;

        GameManager.Instance?.AddScore(scoreValue);

        if (collectSound != null)
        {
            collectSound.transform.SetParent(null);
            collectSound.Play();
            Destroy(collectSound.gameObject, collectSound.clip != null ? collectSound.clip.length : 1f);
        }

        if (destroyOnCollect)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }
}
