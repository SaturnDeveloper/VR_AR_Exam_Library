using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Simple gaze pointer based on Unity UI EventSystem events.
/// Sends pointer enter, exit and click events to objects hit by a ray from the camera.
/// Add PhysicsRaycaster to the camera and EventTrigger components to interactable objects.
/// </summary>
public class GazeInteractionSource : MonoBehaviour
{
    [SerializeField] private Camera gazeCamera;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private LayerMask interactableLayers = ~0;
    [SerializeField] private KeyCode clickKey = KeyCode.Space;
    [SerializeField] private bool clickOnTouch = true;

    private GameObject currentTarget;
    private readonly PointerEventData pointerData = new PointerEventData(EventSystem.current);

    private void Update()
    {
        if (gazeCamera == null) gazeCamera = Camera.main;
        if (gazeCamera == null || EventSystem.current == null) return;

        Ray ray = new Ray(gazeCamera.transform.position, gazeCamera.transform.forward);
        GameObject hitObject = null;

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableLayers))
        {
            hitObject = hit.collider.gameObject;
        }

        if (hitObject != currentTarget)
        {
            if (currentTarget != null)
            {
                ExecuteEvents.Execute(currentTarget, pointerData, ExecuteEvents.pointerExitHandler);
            }

            currentTarget = hitObject;

            if (currentTarget != null)
            {
                ExecuteEvents.Execute(currentTarget, pointerData, ExecuteEvents.pointerEnterHandler);
            }
        }

        bool clicked = Input.GetKeyDown(clickKey) || (clickOnTouch && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
        if (clicked && currentTarget != null)
        {
            ExecuteEvents.Execute(currentTarget, pointerData, ExecuteEvents.pointerClickHandler);
        }
    }
}
