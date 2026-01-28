using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoEventController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject endPanel;

    void Start()
    {
        // Đăng ký event
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;

        videoPlayer.Prepare(); // Chuẩn bị video
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video đã sẵn sàng");
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video kết thúc");

        if (endPanel != null)
        {
            endPanel.SetActive(true);
        }

        // Nếu muốn chuyển scene thì dùng dòng dưới
        // SceneManager.LoadScene("MainMenu");
    }
}
