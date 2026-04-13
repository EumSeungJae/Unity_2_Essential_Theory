using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    public float jumpForce = 5f;
    public float gravity = -9.8f;

    private float yVelocity;
    private bool isGrounded;

    private CharacterController controller;
    private Vector2 moveInput;
    private Camera cam;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main;
    }

    void Update()
    {
        Move();
        Rotate();
    }

    void Move()
    {
        // 바닥 체크
        isGrounded = controller.isGrounded;

        if (isGrounded && yVelocity < 0)
        {
            yVelocity = -2f; // 바닥 붙이기
        }

        // 이동 입력
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);

        // 점프
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            yVelocity = jumpForce;
        }

        // 중력 적용
        yVelocity += gravity * Time.deltaTime;

        move.y = yVelocity;

        controller.Move(move * moveSpeed * Time.deltaTime);

        ////
        if (jumpPressed && isGrounded)
        {
            yVelocity = jumpForce;
        }
    }


    void Rotate()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);

        float distance;

        if (plane.Raycast(ray, out distance))
        {
            Vector3 target = ray.GetPoint(distance);
            Vector3 direction = target - transform.position;

            direction.y = 0;

            transform.forward = direction;
        }
    }

    public void OnMove(UnityEngine.InputSystem.InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private bool jumpPressed;

    public void OnJump(UnityEngine.InputSystem.InputValue value)
    {
        jumpPressed = value.isPressed;
    }


}