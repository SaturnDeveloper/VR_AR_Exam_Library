using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Animator anim;
    private bool isOpen = false;

    public void ToggleDoor()
    {
        isOpen = !isOpen;
        anim.SetBool("open", isOpen);
    }
}