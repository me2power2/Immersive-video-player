using UnityEngine;
using UnityEngine.SceneManagement;
using SFB;
using System.IO;

public class MenuController : MonoBehaviour
{
    public void LoadVideo()
    {
        string lastFolder = PlayerPrefs.GetString("LastFolder", "");

        var paths = StandaloneFileBrowser.OpenFilePanel(
            "Select Video",
            lastFolder,
            new[] {
                new ExtensionFilter("Video Files", "mp4", "mov", "avi", "mkv")
            },
            false);

        if (paths.Length == 0)
            return;

        VideoSession.VideoPath = paths[0];

        string folder = Path.GetDirectoryName(paths[0]);

        if (!string.IsNullOrEmpty(folder))
        {
            PlayerPrefs.SetString("LastFolder", folder);
            PlayerPrefs.Save();
        }

        SceneManager.LoadScene("Player");
    }
}