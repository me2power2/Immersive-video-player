using UnityEngine;

public class ProjectionMeshController : MonoBehaviour
{
    [SerializeField] private GameObject video360Object;
    [SerializeField] private GameObject video270Object;

    private void Start()
    {
        ApplyProjection();
    }

    private void ApplyProjection()
    {
        bool use270 = VideoSession.Projection == VideoProjection.Video270;

        video360Object.SetActive(!use270);
        video270Object.SetActive(use270);
    }
}