using UnityEngine;

public class GazeHighlight : MonoBehaviour
{
    public Material normalMat;
    public Material highlightMat;

    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    public void OnPointerEnter()
    {
        rend.material = highlightMat;
    }

    public void OnPointerExit()
    {
        rend.material = normalMat;
    }
}