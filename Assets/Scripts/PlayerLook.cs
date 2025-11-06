using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform cameraTransform;
    public MainMenu menuScript;

    [Header("Settings")]
    [SerializeField]
    private float mouseSensitivity = 100f;

    private Vector2 lookInput;
    private float xRotation = 0f;
    private bool instructionsActive = true;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }

    void Update()
    {
        if (instructionsActive)
        {
            if (!menuScript.GetInstructionsStatus())
            {
                instructionsActive = false;
            }
        }
        else
        {
            float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
            float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            transform.Rotate(Vector3.up * mouseX);
        }
    }
}
