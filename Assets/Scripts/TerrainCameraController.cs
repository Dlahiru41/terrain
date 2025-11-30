using UnityEngine;

/// <summary>
/// Simple camera controller for viewing the terrain
/// </summary>
public class TerrainCameraController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float fastMoveSpeed = 20f;
    [SerializeField] private float rotationSpeed = 3f;
    
    [Header("Mouse Look")]
    [SerializeField] private bool enableMouseLook = true;
    [SerializeField] private float mouseSensitivity = 2f;
    
    private float yaw = 0f;
    private float pitch = 0f;
    private bool isMouseLookActive = false;

    private void Start()
    {
        // Set initial rotation
        Vector3 rotation = transform.eulerAngles;
        yaw = rotation.y;
        pitch = rotation.x;
    }

    private void Update()
    {
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        float speed = Input.GetKey(KeyCode.LeftShift) ? fastMoveSpeed : moveSpeed;
        
        Vector3 movement = Vector3.zero;

        // WASD movement
        if (Input.GetKey(KeyCode.W))
            movement += transform.forward;
        if (Input.GetKey(KeyCode.S))
            movement -= transform.forward;
        if (Input.GetKey(KeyCode.A))
            movement -= transform.right;
        if (Input.GetKey(KeyCode.D))
            movement += transform.right;
        
        // Up/Down movement
        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space))
            movement += Vector3.up;
        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftControl))
            movement -= Vector3.up;

        transform.position += movement.normalized * speed * Time.deltaTime;
    }

    private void HandleRotation()
    {
        // Right mouse button for mouse look
        if (enableMouseLook)
        {
            if (Input.GetMouseButtonDown(1))
            {
                isMouseLookActive = true;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            
            if (Input.GetMouseButtonUp(1))
            {
                isMouseLookActive = false;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (isMouseLookActive)
            {
                yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
                pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
                pitch = Mathf.Clamp(pitch, -90f, 90f);

                transform.eulerAngles = new Vector3(pitch, yaw, 0f);
            }
        }

        // Arrow key rotation
        if (Input.GetKey(KeyCode.LeftArrow))
            transform.Rotate(Vector3.up, -rotationSpeed);
        if (Input.GetKey(KeyCode.RightArrow))
            transform.Rotate(Vector3.up, rotationSpeed);
        if (Input.GetKey(KeyCode.UpArrow))
            transform.Rotate(Vector3.right, -rotationSpeed);
        if (Input.GetKey(KeyCode.DownArrow))
            transform.Rotate(Vector3.right, rotationSpeed);
    }

    private void OnApplicationFocus(bool focus)
    {
        if (!focus && isMouseLookActive)
        {
            isMouseLookActive = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}

