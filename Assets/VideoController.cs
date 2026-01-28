using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    private VideoPlayer videoPlayer;

    void Start()
    {
        // Lấy VideoPlayer trên cùng GameObject
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void Update()
    {
        // Nhấn phím V để Play video
        if (Input.GetKeyDown(KeyCode.V))
        {
            videoPlayer.Play();
        }
    }
}
