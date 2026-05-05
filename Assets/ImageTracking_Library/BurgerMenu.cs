using UnityEngine;

public class BurgerMenu : MonoBehaviour
{
    public GameObject menuPanel;

    public void ToggleMenu()
    {
        menuPanel.SetActive(!menuPanel.activeSelf);
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
    }
}