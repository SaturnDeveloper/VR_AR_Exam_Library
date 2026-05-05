using UnityEngine;

/// <summary>
/// Adds subtle random flickering to a torch point light.
/// Recommended audio source settings: Loop on, Spatial Blend 1, Linear rolloff, Min 0.01, Max 10.
/// </summary>
[RequireComponent(typeof(Light))]
public class TorchFlicker : MonoBehaviour
{
    [SerializeField] private float baseIntensity = 1.2f;
    [SerializeField] private float flickerAmount = 0.35f;
    [SerializeField] private float flickerSpeed = 18f;

    private Light torchLight;
    private float noiseOffset;

    private void Awake()
    {
        torchLight = GetComponent<Light>();
        noiseOffset = Random.Range(0f, 1000f);
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(noiseOffset, Time.time * flickerSpeed);
        torchLight.intensity = baseIntensity + (noise - 0.5f) * flickerAmount;
    }
}
