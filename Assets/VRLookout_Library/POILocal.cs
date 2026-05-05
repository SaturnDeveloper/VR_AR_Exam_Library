using UnityEngine;

public class POILocal : MonoBehaviour
{
    public GameObject infoUI;

    public void OnPointerEnter()
    {
        infoUI.SetActive(true);
    }

    public void OnPointerExit()
    {
        infoUI.SetActive(false);
    }
}