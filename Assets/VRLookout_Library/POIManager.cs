using UnityEngine;

[System.Serializable]
public struct POIInitData
{
    public GameObject player;
    public Transform camera;
}

public class POIManager : MonoBehaviour
{
    public void Init(POIInitData data)
    {
        // Setup
        Debug.Log("POI initialized");
    }
}