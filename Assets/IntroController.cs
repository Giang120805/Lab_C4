using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public AudioSource bgm;
    public string gameplaySceneName = "GameScene";

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd;
        videoPlayer.Play();
        bgm.Play();
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        LoadGameplay();
    }

    public void SkipIntro()
    {
        LoadGameplay();
    }

    void LoadGameplay()
    {
        bgm.Stop();
        SceneManager.LoadScene(gameplaySceneName);
    }
}
