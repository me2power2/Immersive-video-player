using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoFadeController : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private CanvasGroup previewFade;
    [SerializeField] private CanvasGroup headsetFade;

    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float endingFadeDuration = 1f;

    private bool endingFadeStarted;

    private void Awake()
    {
        SetAlpha(1f);
    }

    private void OnEnable()
    {
        playerController.FirstFrameShown += FadeIn;
    }

    private void OnDisable()
    {
        playerController.FirstFrameShown -= FadeIn;
    }

    private void Update()
    {
        if (videoPlayer.isLooping)
            return;

        if (endingFadeStarted || !videoPlayer.isPlaying || videoPlayer.length <= 0)
            return;

        double remaining = videoPlayer.length - videoPlayer.time;

        if (remaining <= endingFadeDuration)
        {
            endingFadeStarted = true;
            StartCoroutine(Fade(0f, 1f, Mathf.Max(0.01f, (float)remaining)));
        }
    }

    private void FadeIn()
    {
        StartCoroutine(Fade(1f, 0f, fadeInDuration));
    }

    public void FadeOutAndReturnToMenu()
{
    StartCoroutine(FadeOutThenLoadMenu());
}

    private IEnumerator FadeOutThenLoadMenu()
    {
        yield return StartCoroutine(Fade(0f, 1f, fadeInDuration));
        SceneManager.LoadScene("Menu");
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(from, to, elapsed / duration));
            yield return null;
        }

        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        previewFade.alpha = alpha;
        headsetFade.alpha = alpha;
    }
}