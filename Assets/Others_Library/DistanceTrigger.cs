using UnityEngine;

public class DistanceTrigger : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;

    void Update()
    {
        if (Vector3.Distance(transform.position, target.position) < distance)
        {
            Debug.Log("Triggered");
        }
    }
}