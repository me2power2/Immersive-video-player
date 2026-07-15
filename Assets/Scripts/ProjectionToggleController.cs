using UnityEngine;
using UnityEngine.UI;

public class ProjectionToggleController : MonoBehaviour
{
    [SerializeField] private Toggle projectionToggle;

    private void Start()
    {
        projectionToggle.isOn = PlayerPrefs.GetInt("Projection", 0) == 1;

        UpdateProjection(projectionToggle.isOn);
        projectionToggle.onValueChanged.AddListener(UpdateProjection);
    }

    private void UpdateProjection(bool isOn)
    {
        if (isOn)
            VideoSession.Projection = VideoProjection.Video360;
        else
            VideoSession.Projection = VideoProjection.Video270;

        PlayerPrefs.SetInt(
                 "Projection",
                    VideoSession.Projection == VideoProjection.Video360 ? 1 : 0);
        PlayerPrefs.Save();
    }
}