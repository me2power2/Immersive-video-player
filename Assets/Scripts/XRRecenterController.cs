using UnityEngine;
using UnityEngine.InputSystem;

public class XRRecenterController : MonoBehaviour
{
    [SerializeField] private Transform xrCamera;
    [SerializeField] private Transform video360;
    [SerializeField] private Transform video270;

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.cKey.wasPressedThisFrame)
        {
            CenterVideo();
        }
    }

    private void CenterVideo()
    {
        Transform videoObject = GetActiveVideoObject();

        if (videoObject == null)
        {
            Debug.LogWarning("No active video object was found.");
            return;
        }

        Vector3 lookDirection = xrCamera.forward;
        lookDirection.y = 0f;

        Vector3 videoCenterDirection = videoObject.forward;
        videoCenterDirection.y = 0f;

        float yaw = Vector3.SignedAngle(
            videoCenterDirection.normalized,
            lookDirection.normalized,
            Vector3.up);

        videoObject.Rotate(Vector3.up, yaw, Space.World);

        Debug.Log("Video centred.");
    }

    private Transform GetActiveVideoObject()
    {
        if (video360 != null && video360.gameObject.activeInHierarchy)
            return video360;

        if (video270 != null && video270.gameObject.activeInHierarchy)
            return video270;

        return null;
    }
}