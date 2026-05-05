using UnityEngine;

public class ModeSwitcher : MonoBehaviour
{
    public GameObject model;
    public Transform imageTarget;
    public Camera arCamera;
    public Camera mode3DCamera;

    private bool isAR = true;

    public void ToggleMode()
    {
        isAR = !isAR;

        if (isAR)
        {
            mode3DCamera.gameObject.SetActive(false);
            model.transform.SetParent(imageTarget);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
        }
        else
        {
            model.transform.SetParent(null);
            model.transform.position = Vector3.zero;
            model.transform.rotation = Quaternion.identity;

            mode3DCamera.gameObject.SetActive(true);
        }
    }
}