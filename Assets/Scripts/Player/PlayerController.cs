using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpSpeed;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private ParticleSystem landingDustEffect;

    private Rigidbody2D rb2d;
    private PlayerControls inputActions;
    private Vector2 moveInput;
    private Animator animator;
    private SpriteRenderer sr;
    private bool isGrounded;
    private bool jumpRequested;
    private bool wasGrounded;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        inputActions = new PlayerControls();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Movement.Move.performed += OnMove;
        inputActions.Movement.Move.canceled += OnMoveDisabled;
        inputActions.Movement.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        inputActions.Movement.Move.performed -= OnMove;
        inputActions.Movement.Move.canceled -= OnMoveDisabled;
        inputActions.Movement.Jump.performed -= OnJump;
        inputActions.Movement.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveDisabled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded)
            jumpRequested = true;
    }

    private void Update()
    {
        // Ground check pode rodar no Update, já que é só leitura
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", rb2d.linearVelocity.y);

        // Detecta o momento exato em que ele aterrissa
        if (isGrounded && !wasGrounded)
            landingDustEffect.Play();

        wasGrounded = isGrounded;
    }

    private void FixedUpdate()
    {
        rb2d.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb2d.linearVelocity.y);
        animator.SetFloat("Speed", Mathf.Abs(moveInput.x));

        if (jumpRequested)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, 0f); // zera velocidade Y antes de aplicar o pulo, evita pulo mais fraco se já estiver caindo
            rb2d.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
            jumpRequested = false;
        }

        if (rb2d.linearVelocity.y < 0f)
            rb2d.gravityScale = 6f;
        else
            rb2d.gravityScale = 2f;

        if (moveInput.x > 0.01f)
            sr.flipX = false;
        else if (moveInput.x < -0.01f)
            sr.flipX = true;
    }
}