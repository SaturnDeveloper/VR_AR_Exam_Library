using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer player;

    public void PlayPause()
    {
        if (player.isPlaying)
            player.Pause();
        else
            player.Play();
    }
}