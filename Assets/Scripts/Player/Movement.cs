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

    //[Header("GameObject")]
    //[SerializeField] CharacterController playercontroller;

    /*
        [SerializeField] float attackDamage = 1f;//might make a serializeable field script?

        [Header("Hp")]
        [SerializeField] float hp = 1f;
        [SerializeField] float hpDecreaseRate = 1f;
        [SerializeField] float hpIncreaseRate = 1f;

        [Header("Inventory")]
        [SerializeField] int maxInventorySlot = 2;
        [SerializeField] GameObject inventoryUI;
    */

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

    private CharacterController playercontroller;

    void Awake()
    {
        moveAction = InputManager.instance.GetAction("Move");
        jumpAction = InputManager.instance.GetAction("Jump");
        sprintAction = InputManager.instance.GetAction("Sprint");

        playercontroller = GetComponentInChildren<CharacterController>();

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

            moveDirection = moveAmount.y * gameObject.transform.forward + moveAmount.x * gameObject.transform.right;

            playercontroller.Move(moveDirection * walkSpeed * Time.deltaTime);
        }
    }

    void Sprint()
    {
        if (sprintAction.IsPressed())
        {
            playercontroller.Move(moveDirection * sprintSpeed * Time.deltaTime);
        }
    }

    void Jump(InputAction.CallbackContext context)
    {
        if (jumpCount < maxJumps)
        {
            jumpVelocity.y = jumpHeight;
            jumpCount++;
        }

        playercontroller.Move(jumpVelocity * Time.deltaTime);
    }

    void CheckFalling()
    {
        //make sure to be on the ground
        if (playercontroller.isGrounded)
        {
            jumpVelocity = Vector3.zero;
            jumpCount = 0;
            gravity = ogGravity;
            return;
        }
        jumpVelocity.y -= gravity * Time.deltaTime;
        playercontroller.Move(jumpVelocity * Time.deltaTime);
    }

}
