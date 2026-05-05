using UnityEngine;

public class ExpandController : MonoBehaviour
{
    public Animator anim;

    public void SetExpanded(bool value)
    {
        anim.SetBool("expand", value);
    }
}
