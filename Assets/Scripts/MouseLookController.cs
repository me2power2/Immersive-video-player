using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLookController : MonoBehaviour
{
    [SerializeField] private float sensitivity = 0.15f;

    private float yaw;
    private float pitch;

    private void Update()
    {
        /*if (!Mouse.current.leftButton.isPressed)
            return;

        Vector2 delta = Mouse.current.delta.ReadValue();

        yaw += delta.x * sensitivity;
        pitch -= delta.y * sensitivity;
        pitch = Mathf.Clamp(pitch, -85f, 85f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);*/
    }
}