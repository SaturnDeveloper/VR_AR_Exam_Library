using UnityEngine;
using UnityEngine.UI;

public class GazeTimer : MonoBehaviour
{
    public float duration = 2f;
    public Image progressBar;

    private float timer;
    private bool gazing;

    public void StartGaze()
    {
        gazing = true;
        timer = 0;
    }

    public void StopGaze()
    {
        gazing = false;
        progressBar.fillAmount = 0;
    }

    void Update()
    {
        if (!gazing) return;

        timer += Time.deltaTime;
        progressBar.fillAmount = timer / duration;

        if (timer >= duration)
        {
            GetComponent<Interactable>()?.Click();
            StopGaze();
        }
    }
}