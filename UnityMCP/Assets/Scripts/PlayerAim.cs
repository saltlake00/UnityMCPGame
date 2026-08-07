using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    public float mouseSensitivity = 0.15f;
    public float rotationLerp = 15f;
    public bool lockCursor = true;

    private float yaw;

    void Awake()
    {
        yaw = transform.eulerAngles.y;
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        var mouse = Mouse.current;
        if (mouse != null)
        {
            float deltaX = mouse.delta.x.ReadValue();
            yaw += deltaX * mouseSensitivity;
        }

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}
