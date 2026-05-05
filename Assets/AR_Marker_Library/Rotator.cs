using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float speed = 50f;
    private bool isActive = true;

    void Update()
    {
        if (isActive)
            transform.Rotate(Vector3.up * speed * Time.deltaTime);
    }

    public void Activate(bool value)
    {
        isActive = value;
    }
}
