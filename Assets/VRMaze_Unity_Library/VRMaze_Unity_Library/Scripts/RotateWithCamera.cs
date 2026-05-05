using UnityEngine;

/// <summary>
/// Rotates a world-space bottom menu so that it follows the camera yaw.
/// </summary>
public class RotateWithCamera : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    private void LateUpdate()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform == null) return;

        Vector3 euler = transform.eulerAngles;
        euler.y = cameraTransform.eulerAngles.y;
        transform.rotation = Quaternion.Euler(euler);
    }
}
