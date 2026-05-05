using UnityEngine;

public class InfoController : MonoBehaviour
{
    public string shortName;
    [TextArea]
    public string details;

    public string GetInfo()
    {
        return shortName + "\n" + details;
    }
}
