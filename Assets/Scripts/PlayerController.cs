using UnityEngine;
using UnityEngine.Video;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private RenderTexture videoRenderTexture;

    private void Start()
    {
        videoPlayer.url = VideoSession.VideoPath;

        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.Prepare();
    }

    private void OnPrepared(VideoPlayer source)
    {
        Debug.Log("Video prepared");

    int width = (int)source.width;
    int height = (int)source.height;

    if (width > 0 && height > 0 &&
        (videoRenderTexture.width != width ||
         videoRenderTexture.height != height))
        {
            videoRenderTexture.Release();
            videoRenderTexture.width = width;
            videoRenderTexture.height = height;
            videoRenderTexture.Create();

            source.targetTexture = videoRenderTexture;
        }

        source.Play();
        source.Pause();
    }
}