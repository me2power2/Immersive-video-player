using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEngine.UI;
using UnityEngine.InputSystem;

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
    if (Keyboard.current.spaceKey.wasPressedThisFrame)
    {
        PlayPauseVideo();
    }

    if (Keyboard.current.escapeKey.wasPressedThisFrame)
    {
        BackToMenu();
    }

    if (Keyboard.current.enterKey.wasPressedThisFrame ||
        Keyboard.current.numpadEnterKey.wasPressedThisFrame)
    {
        StopVideo();
    }
}

}