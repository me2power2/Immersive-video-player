using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Camera))]
public class DisableXRRendering : MonoBehaviour
{
    private void Awake()
    {
        Camera cameraComponent = GetComponent<Camera>();
        UniversalAdditionalCameraData cameraData =
            cameraComponent.GetUniversalAdditionalCameraData();

        cameraData.allowXRRendering = false;
    }
}