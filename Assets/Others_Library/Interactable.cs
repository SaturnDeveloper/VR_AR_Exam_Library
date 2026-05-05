using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public UnityEvent onClick;
    public UnityEvent onHoverEnter;
    public UnityEvent onHoverExit;

    public void Click()
    {
        onClick?.Invoke();
    }

    public void HoverEnter()
    {
        onHoverEnter?.Invoke();
    }

    public void HoverExit()
    {
        onHoverExit?.Invoke();
    }
}