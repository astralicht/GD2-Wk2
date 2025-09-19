using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] public float mouseSensitivity = 100f;
    [SerializeField] public float movementSpeed = 3f;
    [SerializeField] public float jumpHeight = 1f;
    public Transform mainCamera;
    public Transform headMesh;

    [SerializeField] public float gravity = -9.81f;

    private float xRotation = 0f;
    private CharacterController controller;
    private Vector3 velocity;
    private float speedMult = 1f;

    private Animator animator;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        headMesh.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
            animator.SetBool("Jump", false);
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        if (horizontal != 0 || vertical != 0)
        {
            animator.SetBool("Idle", false);
            
            if (Input.GetKey(KeyCode.LeftShift))
            {
                speedMult = 2f;
                animator.SetBool("Walk", false);
                animator.SetBool("Sprint", true);
            }
            else
            {
                speedMult = 1f;
                animator.SetBool("Walk", true);
                animator.SetBool("Sprint", false);
            }
        }
        else
        {
            animator.SetBool("Walk", false);
            animator.SetBool("Sprint", false);
            animator.SetBool("Idle", true);
        }

        Vector3 move = transform.right * horizontal + transform.forward * vertical;

        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetBool("Walk", false);
            animator.SetBool("Sprint", false);
            animator.SetBool("Idle", false);
            animator.SetBool("Jump", true);
        }

        if ((controller.collisionFlags & CollisionFlags.Above) != 0)
        {
            velocity.y = 0;
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move((move * movementSpeed * speedMult + velocity) * Time.deltaTime);
    }
}
