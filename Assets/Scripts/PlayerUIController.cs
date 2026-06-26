using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class PlayerUIController : MonoBehaviour
{

 [SerializeField] private VideoPlayer videoPlayer;

public void PlayPauseVideo()
{
    if (videoPlayer.isPlaying)
    {
        videoPlayer.Pause();
    }
    else
    {
        videoPlayer.Play();
    }
}

    public void StopVideo()
    {
        videoPlayer.Stop();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}