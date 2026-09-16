using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerUIController : MonoBehaviour
{

 [SerializeField] private VideoPlayer videoPlayer;
 [SerializeField] private Slider progressSlider;
 [SerializeField] private Image playPauseIcon;
 [SerializeField] private Toggle loopToggle;
[SerializeField] private VideoFadeController videoFadeController;
 [SerializeField] private Sprite playSprite;

 [SerializeField] private Sprite pauseSprite;

private void Start()
{
    UpdatePlayPauseIcon();

    loopToggle.isOn = VideoSession.Loop;
    videoPlayer.isLooping = VideoSession.Loop;

    loopToggle.onValueChanged.AddListener(UpdateLoop);
}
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
    
    UpdatePlayPauseIcon();
}
private void UpdatePlayPauseIcon()
{
    playPauseIcon.sprite = videoPlayer.isPlaying ? pauseSprite : playSprite;
}

    public void StopVideo()
    {
        videoPlayer.Stop();
    }

    public void BackToMenu()
    {
        videoFadeController.FadeOutAndReturnToMenu();
    }

private void UpdateLoop(bool isOn)
{
    VideoSession.Loop = isOn;
    videoPlayer.isLooping = isOn;

    PlayerPrefs.SetInt("Loop", isOn ? 1 : 0);
    PlayerPrefs.Save();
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