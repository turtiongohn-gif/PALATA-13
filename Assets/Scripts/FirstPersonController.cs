using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private MobileJoystick joystick;
    [SerializeField] private MobileLookArea lookArea;
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2.2f;
    [SerializeField] private float runSpeed = 3.8f;
    [SerializeField] private float gravity = -18f;
    [SerializeField] private float lookSensitivity = 0.12f;
    [SerializeField] private float pitchLimit = 82f;
    [Header("Camera")]
    [SerializeField] private float bobAmount = 0.025f;
    [SerializeField] private float bobSpeed = 8f;

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private float pitch;
    private bool running;
    private bool crouching;
    private float bobTime;
    private Vector3 cameraStart;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (!playerCamera) playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera) cameraStart = playerCamera.transform.localPosition;
    }

    private void Update()
    {
        Vector2 move = joystick ? joystick.Value : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector2 look = lookArea ? lookArea.ConsumeDelta() : new Vector2(Input.GetAxis("Mouse X") * 8f, Input.GetAxis("Mouse Y") * 8f);
        transform.Rotate(Vector3.up, look.x * lookSensitivity);
        pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -pitchLimit, pitchLimit);
        if (playerCamera) playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

        float speed = (running ? runSpeed : walkSpeed) * (crouching ? 0.55f : 1f);
        Vector3 horizontal = (transform.right * move.x + transform.forward * move.y) * speed;
        if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move((horizontal + verticalVelocity) * Time.deltaTime);

        if (playerCamera)
        {
            if (move.sqrMagnitude > 0.02f && controller.isGrounded) bobTime += Time.deltaTime * bobSpeed;
            float bob = move.sqrMagnitude > 0.02f ? Mathf.Sin(bobTime) * bobAmount : 0f;
            playerCamera.transform.localPosition = Vector3.Lerp(playerCamera.transform.localPosition, cameraStart + Vector3.up * bob, Time.deltaTime * 8f);
        }
    }

    public void SetRunning(bool value) => running = value;
    public void SetCrouching(bool value) => crouching = value;
}