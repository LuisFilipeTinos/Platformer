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

    //Métodos do ciclo de vida do MonoBehaviour
    //Chamados automaticamente pela Unity sempre que o GameObject (ou componente) é ativado ou desativado
    //Exemplo: SetActive(true) ou SetActive(false) | Awake(no caso do OnEnable) e Destroy(no caso do OnDisable)
    private void OnEnable()
    {
        inputActions.Enable(); //ativando o mapa de ações
        inputActions.Movement.Move.performed += OnMove; //inscrevendo os métodos como callbacks para os eventos
        inputActions.Movement.Move.canceled += OnMoveDisabled;
        inputActions.Movement.Jump.performed += OnJump;
    }

    private void OnDisable()
    {
        inputActions.Movement.Move.performed -= OnMove;
        inputActions.Movement.Move.canceled -= OnMoveDisabled;
        inputActions.Movement.Jump.performed -= OnJump;
        inputActions.Movement.Disable(); //desativando o mapa de ações
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveDisabled(InputAction.CallbackContext context) //necessário manter o parâmetro mesmo não usando-o
    {
        moveInput = Vector2.zero;
    }

    private void OnJump(InputAction.CallbackContext context) //necessário manter o parâmetro mesmo não usando-o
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

    /*
     * O FixedUpdate é recomendado para física porque 
     * cada execução sua corresponde a um passo de tempo 
     * constante e previsível, garantindo que os cálculos de física 
     * (velocidade, forças, colisões) sejam consistentes e determinísticos 
     * independente do FPS. Já o Update roda a uma taxa variável — atrelada à renderização — 
     * então usar ele para física faria os cálculos dependerem de quão rápido ou 
     * devagar os frames estão sendo desenhados.
     * 
     * A causa raiz é: física precisa de um "relógio" estável para calcular corretamente 
     * integração de velocidade, resolução de colisões, etc. Se o intervalo de tempo entre os 
     * cálculos varia (como no Update), você introduz inconsistência nos resultados — o mesmo 
     * input pode gerar deslocamentos diferentes dependendo do FPS do momento, e simulações 
     * de colisão ficam menos previsíveis (túnel através de objetos finos em frames longos, por exemplo). 
     * O FixedUpdate, ao rodar em intervalos constantes, elimina essa variável do problema — 
     * mesmo que a frequência dele em tempo real oscile um pouco em momentos de lag, cada passo 
     * individual continua representando a mesma "fatia de tempo" pra física.
     */

    private void FixedUpdate()
    {
        //Não precisamos de time.deltaTime aqui - FixedUpdate já roda em um intervalo de tempo fixo e constante (por padrão 0.02s)
        rb2d.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb2d.linearVelocity.y);
        animator.SetFloat("Speed", Mathf.Abs(moveInput.x));

        if (jumpRequested)
        {
            //rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, 0f); // zera velocidade Y antes de aplicar o pulo, evita pulo mais fraco se já estiver caindo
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