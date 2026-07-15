using UnityEngine;
using UnityEngine.InputSystem;

public class XRRecenterController : MonoBehaviour
{
    [SerializeField] private Transform xrCamera;
    [SerializeField] private Transform meshesParent;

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
        Vector3 lookDirection = xrCamera.forward;
        lookDirection.y = 0f;

        Vector3 videoCenterDirection = meshesParent.forward;
        videoCenterDirection.y = 0f;

        float yaw = Vector3.SignedAngle(
            videoCenterDirection.normalized,
            lookDirection.normalized,
            Vector3.up);

        meshesParent.Rotate(Vector3.up, yaw, Space.World);
    }
}