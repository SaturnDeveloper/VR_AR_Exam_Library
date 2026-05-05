using UnityEngine;
using TMPro;

public class InfoSurfaceController : MonoBehaviour
{
    public TextMeshProUGUI text;

    public void SetText(string t)
    {
        text.text = t;
    }
}
