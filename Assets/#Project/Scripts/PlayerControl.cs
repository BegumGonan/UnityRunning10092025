using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{

    //public InputActions actions;

    public InputActionAsset actions;
    [SerializeField] private GameObject ground;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float jumpForce = 5f;
    private InputAction xAxis;
    private InputAction jumpAxis;

    private Rigidbody rb;
    private bool isGrounded = true;

    void Awake()
    {
        xAxis = actions.FindActionMap("CubeActionsMap").FindAction("XAxis");
        jumpAxis = actions.FindActionMap("CubeActionsMap").FindAction("JumpAxis");

        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        actions.FindActionMap("CubeActionsMap").Enable();
    }

    void OnDisable()
    {
        actions.FindActionMap("CubeActionsMap").Disable();
    }

    void Update()
    {
        MoveX();
        MoveForward();
        if (jumpAxis.triggered && isGrounded)
        {
            Jump();
        }
    }

    private void MoveX()
    {
        float xMove = xAxis.ReadValue<float>();
        transform.position += speed * Time.deltaTime * xMove * transform.right;
    }

    private void MoveForward()
    {
        transform.position += speed * Time.deltaTime * transform.forward;
    }

    private void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce);
        isGrounded = false;
    }

       void OnCollisionEnter(Collision collision)
   {
       if (collision.gameObject == ground)
       {
           isGrounded = true;
       }
   }
}
