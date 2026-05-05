using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject menu;

    public void ToggleMenu()
    {
        menu.SetActive(!menu.activeSelf);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void Reload()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}