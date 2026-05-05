using UnityEngine;

public class MarkerTrackingStatus : MonoBehaviour
{
    public GameObject noTrackingUI;
    public bool detected;

    void Update()
    {
        noTrackingUI.SetActive(!detected);
    }
}
