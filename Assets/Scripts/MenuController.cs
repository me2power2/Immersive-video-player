using UnityEngine;
using UnityEngine.SceneManagement;
using SFB;

public class MenuController : MonoBehaviour
{
    public void LoadVideo()
    {
        var paths = StandaloneFileBrowser.OpenFilePanel(
            "Select Video",
            "",
            new[] {
                new ExtensionFilter("Video Files", "mp4", "mov", "avi", "mkv")
            },
            false);

        if (paths.Length == 0)
            return;

        VideoSession.VideoPath = paths[0];
        SceneManager.LoadScene("Player");
    }
}