using UnityEngine;

public class ModelController : MonoBehaviour
{
    public GameObject[] fields;

    public void ActivateField(GameObject obj, bool value)
    {
        foreach (var field in fields)
        {
            Rotator r = field.GetComponent<Rotator>();

            if (obj == null)
                r.Activate(true);
            else if (field == obj)
                r.Activate(!value);
            else
                r.Activate(value);
        }
    }

    public string GetInfo(GameObject obj)
    {
        InfoController info = obj.GetComponent<InfoController>();
        return info != null ? info.GetInfo() : "";
    }
}
