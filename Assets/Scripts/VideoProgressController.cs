using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class VideoProgressController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Slider slider;

    private bool isDragging = false;

    private void Update()
    {
        if (isDragging)
            return;

        if (!videoPlayer.isPrepared || videoPlayer.length <= 0)
            return;

        slider.SetValueWithoutNotify(
            (float)(videoPlayer.time / videoPlayer.length));
    }

    public void BeginDrag()
    {
        isDragging = true;
    }

    public void EndDrag()
    {
        videoPlayer.time = slider.value * videoPlayer.length;
        StartCoroutine(ResumeUpdates());
    }

    private IEnumerator ResumeUpdates()
    {
        yield return null;
        isDragging = false;
    }
}