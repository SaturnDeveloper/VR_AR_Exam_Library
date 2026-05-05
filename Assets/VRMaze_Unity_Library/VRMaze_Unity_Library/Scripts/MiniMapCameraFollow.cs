using UnityEngine;

/// <summary>
/// Attach to the orthographic minimap camera.
/// The camera follows the player from above and renders to a RenderTexture.
/// </summary>
public class MiniMapCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float height = 35f;
    [SerializeField] private bool rotateWithTarget = true;

    private void LateUpdate()
    {
        if (target == null && GameManager.Instance != null)
        {
            target = GameManager.Instance.Player;
        }

        if (target == null) return;

        transform.position = new Vector3(target.position.x, height, target.position.z);
        transform.rotation = rotateWithTarget
            ? Quaternion.Euler(90f, target.eulerAngles.y, 0f)
            : Quaternion.Euler(90f, 0f, 0f);
    }
}
