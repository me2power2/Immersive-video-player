using UnityEngine;
using UnityEngine.UI;

public class ProjectionToggleController : MonoBehaviour
{
    [SerializeField] private Toggle projectionToggle;

    private void Start()
    {
        UpdateProjection(projectionToggle.isOn);
        projectionToggle.onValueChanged.AddListener(UpdateProjection);
    }

    private void UpdateProjection(bool isOn)
    {
        if (isOn)
            VideoSession.Projection = VideoProjection.Video270;
        else
            VideoSession.Projection = VideoProjection.Video360;
    }
}