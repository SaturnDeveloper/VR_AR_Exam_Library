using UnityEngine;

public class RendererFixer : MonoBehaviour
{
    public void AdjustRenderersColliders(GameObject obj, bool value)
    {
        if (obj == null) return;

        var renderer = obj.GetComponent<Renderer>();
        if (renderer != null) renderer.enabled = value;

        var collider = obj.GetComponent<Collider>();
        if (collider != null) collider.enabled = value;

        foreach (Transform child in obj.transform)
        {
            AdjustRenderersColliders(child.gameObject, value);
        }
    }
}