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
        VideoSession.Projection = isOn
            ? VideoProjection.Video270
            : VideoProjection.Video360;
    }
}