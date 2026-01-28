using UnityEngine;
using UnityEngine.Video;

public class VideoController1 : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (!videoPlayer.isPlaying)
                videoPlayer.Play();
            else
                videoPlayer.Pause();
        }
    }
}
