using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEngine.UI;

public class PlayerUIController : MonoBehaviour
{

 [SerializeField] private VideoPlayer videoPlayer;
 [SerializeField] private Slider progressSlider;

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

    private void Update()
{
    if (!videoPlayer.isPrepared)
        return;

    if (videoPlayer.length > 0)
    {
        progressSlider.value =
            (float)(videoPlayer.time / videoPlayer.length);
    }
}
}