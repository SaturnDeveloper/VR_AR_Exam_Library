using UnityEngine;

/// <summary>
/// Keeps a front menu in front of the player camera when opened.
/// Button/EventTrigger methods can call Back, Reset, Quit.
/// </summary>
public class WorldSpaceMenu : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float distance = 2f;
    [SerializeField] private float heightOffset = -0.15f;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void ShowInFront()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            forward.y = 0f;
            forward.Normalize();

            transform.position = cameraTransform.position + forward * distance + Vector3.up * heightOffset;
            transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        }

        gameObject.SetActive(true);
    }

    public void Back()
    {
        gameObject.SetActive(false);
    }

    public void ResetButton()
    {
        GameManager.Instance?.ResetGame();
    }

    public void QuitButton()
    {
        GameManager.Instance?.QuitGame();
    }
}
