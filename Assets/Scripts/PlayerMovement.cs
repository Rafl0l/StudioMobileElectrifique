
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [Header("Game Movement")] 
    private float horizontal;
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpingPower = 35f;
    private bool isFacingRight = true;

    InputAction MoveAction;

    InputAction JumpAction;


    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Game Feel")]
    [SerializeField] private float coyote_time = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    void Update()
    {
        horizontal = 0f;

        horizontal = MoveAction.ReadValue<Vector2>().x;

        /* Quand on ne touche plus le sol, on incrémente le timer du coyote time.
           Si le joueur appuie sur le bouton dans la fenêtre de saut, il pourra sauter à nouveau. */

        if (IsGrounded())
            coyoteTimeCounter = coyote_time;
        else
            coyoteTimeCounter -= Time.deltaTime;

        /* Le jump buffer permet d'ouvrir une fenêtre de saut lorsque le joueur appuie à nouveau sur le bouton saut avant de toucher le sol.
            Si le joueur appuie à nouveau pendant la fenêtre de saut, il pourra également sauter à nouveau. */

        if (JumpAction.WasPressedThisFrame())
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f; // empêche un double saut
        }

        // On vérifie si le joueur est sur le sol pour autoriser le saut

        if (JumpAction.ReadValue<float>() == 1 && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
        }

        // Plus on appuie longtemps, plus le joueur saute haut 

        if (JumpAction.WasReleasedThisFrame())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        Flip();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(
            groundCheck.position,
            0.2f,
            groundLayer
        );
    }

    private void Flip() // On retourne le sprite du joueur quand on change de direction. 
    {
        if ((isFacingRight && horizontal < 0f) ||
            (!isFacingRight && horizontal > 0f))
        {
            isFacingRight = !isFacingRight;

            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
    private void Awake() // on initialise les différents inputs
    {
        MoveAction = InputSystem.actions.FindAction("Player/Move");
        JumpAction = InputSystem.actions.FindAction("Player/Jump");
    }
}
