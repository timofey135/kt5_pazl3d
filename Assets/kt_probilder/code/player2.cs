using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleWASD : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 8f;

    private Vector2 moveInput;
    private Rigidbody rb;
    private bool isJumping;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Проверка на землю (луч из центра объекта вниз)
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        // Прыжок
        if (isJumping && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isJumping = false;
        }
    }

    void FixedUpdate()
    {
        // Движение относительно поворота персонажа (не камеры!)
        Vector3 moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;
        moveDirection.Normalize();

        // Перемещение через Rigidbody
        Vector3 move = moveDirection * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isJumping = true;
        }
    }
}