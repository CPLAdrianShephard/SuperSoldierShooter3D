using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform CameraPivot;
    [SerializeField] private float MoveSpeed = 8f;
    [SerializeField] private float MouseSensitivity = 0.15f;
    [SerializeField] private float Gravity = -20f;
    [SerializeField] private float JumpHeight = 1.6f;
    private CharacterController Controller;
    private Vector3 VerticalVelocity;
    private float Pitch;
    private void Awake()
    {
        Controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Look();
        Move();
    }
    private void Look()
    {
        if (Mouse.current == null)
        {
            return;
        }
        Vector2 delta = Mouse.current.delta.ReadValue() * MouseSensitivity;
        transform.Rotate(Vector3.up * delta.x);
        Pitch -= delta.y;
        Pitch = Mathf.Clamp(Pitch, -85f, 85f);
        CameraPivot.localRotation = Quaternion.Euler(Pitch, 0f, 0f);
    }
    private void Move()
    {
        if (Keyboard.current == null)
        {
            return;
        }
        float x = 0f;
        float z = 0f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.wKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;
        Vector3 moveDir = (transform.right * x + transform.forward * z).normalized;
        if (Controller.isGrounded && VerticalVelocity.y < 0f)
        {
            VerticalVelocity.y = -2f;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && Controller.isGrounded)
        {
            VerticalVelocity.y = Mathf.Sqrt(JumpHeight * -2f * Gravity);
        }
        VerticalVelocity.y += Gravity * Time.deltaTime;
        Vector3 finalVelocity = moveDir * MoveSpeed + Vector3.up * VerticalVelocity.y;
        Controller.Move(finalVelocity * Time.deltaTime);
    }
}