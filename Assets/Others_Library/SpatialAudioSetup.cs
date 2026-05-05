using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SpatialAudioSetup : MonoBehaviour
{
    void Start()
    {
        var a = GetComponent<AudioSource>();

        a.spatialBlend = 1f;
        a.rolloffMode = AudioRolloffMode.Linear;
        a.minDistance = 0.1f;
        a.maxDistance = 10f;
        a.loop = true;
    }
}