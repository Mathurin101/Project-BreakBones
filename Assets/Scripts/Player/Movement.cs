using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] float walkSpeed = 1f;
    [SerializeField] float sprintSpeed = 1f;
    [SerializeField] float gravity = 9.8f;
    [SerializeField] float jumpHeight = 2f;
    [SerializeField] int maxJumps = 1;
    [SerializeField] float turnSpeed = 0.2f;


    [Header("Player")]
    [SerializeField] GameObject playerBody;

    //actions
    InputAction moveAction;
    InputAction jumpAction;
    InputAction sprintAction;

    //vector
    Vector2 moveAmount;
    Vector3 jumpVelocity;
    Vector3 moveDirection;

    int jumpCount;
    float ogGravity;

    private CharacterController playerController;

    float currentSprintSpeed = 1f;

    void Awake()
    {
        moveAction = InputManager.instance.GetAction("Move");
        jumpAction = InputManager.instance.GetAction("Jump");
        sprintAction = InputManager.instance.GetAction("Sprint");

        playerController = GetComponentInChildren<CharacterController>();

        ogGravity = gravity;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //moveAction.performed += Move;
        jumpAction.performed += Jump;
        //sprintAction.performed += Sprint;
    }

    // Update is called once per frame
    void Update()
    {
        moveAmount = moveAction.ReadValue<Vector2>();

        Move();
        Sprint();
        CheckFalling();
    }

    void Move()
    {
        if (moveAction.IsPressed())
        {
            moveDirection = moveAmount.y * playerBody.transform.forward + moveAmount.x * playerBody.transform.right;

            playerController.Move(moveDirection * walkSpeed * currentSprintSpeed * Time.deltaTime);

            //look rotation
            playerBody.transform.rotation *= Quaternion.Euler(0, moveAmount.x * turnSpeed, 0);
        }
    }

    void Sprint()
    {
        if (sprintAction.IsPressed())
        {
            currentSprintSpeed = sprintSpeed;
            // playercontroller.Move(moveDirection * sprintSpeed * Time.deltaTime);
        }
        if (sprintAction.WasReleasedThisFrame())
        {
            currentSprintSpeed = 1f;
        }
    }

    void Jump(InputAction.CallbackContext context)
    {
        if (jumpCount < maxJumps)
        {
            jumpVelocity.y = jumpHeight;
            jumpCount++;
        }

        playerController.Move(jumpVelocity * Time.deltaTime);
    }

    void CheckFalling()
    {
        //make sure to be on the ground
        if (playerController.isGrounded)
        {
            jumpVelocity = Vector3.zero;
            jumpCount = 0;
            gravity = ogGravity;
            return;
        }
        jumpVelocity.y -= gravity * Time.deltaTime;
        playerController.Move(jumpVelocity * Time.deltaTime);
    }

    public GameObject GetPlayerBody() => playerBody;
}
