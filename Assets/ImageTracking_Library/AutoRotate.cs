using UnityEngine;

public class AutoRotate : MonoBehaviour
{
    public float speed = 30f;
    public bool active = false;

    void Update()
    {
        if (active)
            transform.Rotate(Vector3.up * speed * Time.deltaTime);
    }
}