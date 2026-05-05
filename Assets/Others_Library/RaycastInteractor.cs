using UnityEngine;

public class RaycastInteractor : MonoBehaviour
{
    public Camera cam;
    public float distance = 10f;

    private Interactable current;

    void Update()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance))
        {
            Interactable i = hit.collider.GetComponent<Interactable>();

            if (i != current)
            {
                current?.HoverExit();
                current = i;
                current?.HoverEnter();
            }

            if (Input.GetMouseButtonDown(0))
            {
                current?.Click();
            }
        }
        else
        {
            current?.HoverExit();
            current = null;
        }
    }
}