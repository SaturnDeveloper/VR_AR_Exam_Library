using UnityEngine;
using UnityEngine.InputSystem;

public class ApplicationController : MonoBehaviour
{
    public Camera cam;
    public ModelController modelController;
    public InfoSurfaceController infoSurface;

    public InputActionReference pointer;
    public InputActionReference fire;

    void Update()
    {
        if (fire.action.triggered)
        {
            Vector2 pos = pointer.action.ReadValue<Vector2>();

            Ray ray = cam.ScreenPointToRay(pos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                GameObject obj = hit.collider.gameObject;

                if (obj.CompareTag("center"))
                {
                    modelController.ActivateField(null, true);
                    infoSurface.SetText("");
                }
                else if (obj.CompareTag("field"))
                {
                    modelController.ActivateField(obj, true);
                    infoSurface.SetText(modelController.GetInfo(obj));
                }
            }
        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}
