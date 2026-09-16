using UnityEngine;
using UnityEngine.Video;
using System;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private RenderTexture videoRenderTexture;

    public event Action FirstFrameShown;

    private void Start()
    {
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.frameReady += OnFrameReady;
        videoPlayer.sendFrameReadyEvents = true;

        videoPlayer.targetTexture = videoRenderTexture;
        videoPlayer.url = VideoSession.VideoPath;

        videoPlayer.loopPointReached += OnVideoFinished;

        videoPlayer.isLooping = VideoSession.Loop;

        ClearRenderTexture();
        videoPlayer.Prepare();
    }

    private void OnDestroy()
    {
        videoPlayer.prepareCompleted -= OnPrepared;
        videoPlayer.frameReady -= OnFrameReady;

        videoPlayer.loopPointReached -= OnVideoFinished;
    }

    private void OnPrepared(VideoPlayer source)
    {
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

        ClearRenderTexture();
        source.Play();
    }

    private void OnFrameReady(VideoPlayer source, long frameIndex)
    {
        source.frameReady -= OnFrameReady;
        source.Pause();
        FirstFrameShown?.Invoke();
    }

    private void ClearRenderTexture()
    {
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = videoRenderTexture;
        GL.Clear(true, true, Color.black);
        RenderTexture.active = previous;
    }

   private void OnVideoFinished(VideoPlayer source)
    {
    if (!source.isLooping)
        {
        SceneManager.LoadScene("Menu");
        }
    }
}