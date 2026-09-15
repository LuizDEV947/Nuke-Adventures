using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    // =========================================================
    // MOVEMENT
    // =========================================================

    [Header("Movement")]
    public float speed = 8f;
    public float acceleration = 50f;
    public float deceleration = 60f;

    [Range(0f, 1f)]
    public float airControl = 0.6f;

    // =========================================================
    // JUMP
    // =========================================================

    [Header("Jump")]
    public float jumpForce = 8f;

    // =========================================================
    // COYOTE / BUFFER
    // =========================================================

    [Header("Coyote & Buffer")]
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;

    private float coyoteCounter;
    private float jumpBufferCounter;

    // =========================================================
    // DASH
    // =========================================================

    [Header("Dash")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.8f;

    public bool oneDashPerAirTime = true;

    private bool isDashing;
    private bool canDash = true;
    private float dashCooldownCounter;
    private Coroutine dashCoroutine;

    // =========================================================
    // WALL
    // =========================================================

    [Header("Wall")]
    public KeyCode grabKey = KeyCode.E;

    public float climbSpeed = 4f;
    public float wallSlideSpeed = 2.5f;
    public float wallCheckDistance = 0.12f;

    public bool allowWallClimbDown = true;

    // =========================================================
    // COLLISION
    // =========================================================

    [Header("Collision")]
    public LayerMask groundLayer;

    [Range(0.1f, 1.5f)]
    public float groundCheckWidth = 0.8f;

    public float groundCheckHeight = 0.12f;
    public float groundCheckOffset = 0.03f;

    // =========================================================
    // RESPAWN
    // =========================================================

    [Header("Respawn")]
    public Transform spawnPoint;
    public float fallLimit = -8.3f;

    public ResetObject[] objetosResetaveis;

    private bool isRespawning;

    // =========================================================
    // REFERENCES
    // =========================================================

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer sr;
    private Animator anim;

    private float normalGravity;

    // =========================================================
    // INPUT
    // =========================================================

    private float moveInput;
    private float verticalInput;

    private bool jumpPressed;
    private bool dashPressed;
    private bool grabPressed;

    // =========================================================
    // STATES
    // =========================================================

    private bool isGrounded;
    private bool wasGrounded;

    private bool wallLeft;
    private bool wallRight;

    private bool isRising;
    private bool isFalling;

    private bool justLanded;

    private float landingTimer;

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        if (rb == null)
        {
            Debug.LogError(
                "PlayerMovement: Rigidbody2D não encontrado."
            );

            enabled = false;
            return;
        }

        if (col == null)
        {
            Debug.LogError(
                "PlayerMovement: Collider2D não encontrado."
            );

            enabled = false;
            return;
        }

        if (sr == null)
        {
            Debug.LogWarning(
                "PlayerMovement: SpriteRenderer não encontrado."
            );
        }

        if (anim == null)
        {
            Debug.LogWarning(
                "PlayerMovement: Animator não encontrado."
            );
        }

        normalGravity = rb.gravityScale;

        rb.freezeRotation = true;

        wasGrounded = false;
    }

    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        if (isRespawning)
            return;

        ReadInput();

        CheckGround();
        CheckWalls();

        UpdateCoyoteTime();
        UpdateJumpBuffer();
        UpdateLanding();
        UpdateVerticalState();
        UpdateDashCooldown();

        HandleFlip();

        // =====================================================
        // JUMP
        // =====================================================

        if (jumpPressed)
        {
            jumpPressed = false;

            TryJump();
        }

        // =====================================================
        // DASH
        // =====================================================

        if (dashPressed)
        {
            dashPressed = false;

            if (canDash && !isDashing)
            {
                dashCoroutine = StartCoroutine(Dash());
            }
        }

        // =====================================================
        // ANIMATION
        // =====================================================

        HandleAnimations();

        // =====================================================
        // RESPAWN
        // =====================================================

        if (transform.position.y <= fallLimit)
        {
            Respawn();
        }
    }

    // =========================================================
    // FIXED UPDATE
    // =========================================================

    private void FixedUpdate()
    {
        if (isRespawning)
            return;

        if (isDashing)
            return;

        HandleMovement();
        HandleWallMovement();
    }

    // =========================================================
    // INPUT
    // =========================================================

    private void ReadInput()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // -----------------------------------------------------
        // JUMP
        // -----------------------------------------------------

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpPressed = true;

            jumpBufferCounter = jumpBufferTime;

            if (anim != null)
            {
                anim.SetTrigger("JumpPrepare");
            }
        }

        // -----------------------------------------------------
        // DASH
        // -----------------------------------------------------

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            dashPressed = true;
        }

        // -----------------------------------------------------
        // WALL GRAB
        // -----------------------------------------------------

        grabPressed = Input.GetKey(grabKey);
    }

    // =========================================================
    // GROUND
    // =========================================================

    private void CheckGround()
    {
        if (col == null)
            return;

        Bounds bounds = col.bounds;

        Vector2 checkPosition = new Vector2(
            bounds.center.x,
            bounds.min.y - groundCheckOffset
        );

        Vector2 checkSize = new Vector2(
            bounds.size.x * groundCheckWidth,
            groundCheckHeight
        );

        Collider2D hit = Physics2D.OverlapBox(
            checkPosition,
            checkSize,
            0f,
            groundLayer
        );

        isGrounded = hit != null;
    }

    // =========================================================
    // WALL
    // =========================================================

    private void CheckWalls()
    {
        if (col == null)
            return;

        Bounds bounds = col.bounds;

        Vector2 leftOrigin = new Vector2(
            bounds.min.x + 0.01f,
            bounds.center.y
        );

        Vector2 rightOrigin = new Vector2(
            bounds.max.x - 0.01f,
            bounds.center.y
        );

        RaycastHit2D leftHit = Physics2D.Raycast(
            leftOrigin,
            Vector2.left,
            wallCheckDistance,
            groundLayer
        );

        RaycastHit2D rightHit = Physics2D.Raycast(
            rightOrigin,
            Vector2.right,
            wallCheckDistance,
            groundLayer
        );

        wallLeft = leftHit.collider != null;
        wallRight = rightHit.collider != null;
    }

    // =========================================================
    // COYOTE
    // =========================================================

    private void UpdateCoyoteTime()
    {
        if (isGrounded)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        coyoteCounter = Mathf.Max(
            coyoteCounter,
            0f
        );
    }

    // =========================================================
    // JUMP BUFFER
    // =========================================================

    private void UpdateJumpBuffer()
    {
        if (jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;

            jumpBufferCounter = Mathf.Max(
                jumpBufferCounter,
                0f
            );
        }
    }

    // =========================================================
    // JUMP
    // =========================================================

    private void TryJump()
    {
        // -----------------------------------------------------
        // WALL JUMP
        // -----------------------------------------------------

        if (!isGrounded && (wallLeft || wallRight))
        {
            float direction;

            if (wallLeft)
            {
                direction = 1f;
            }
            else
            {
                direction = -1f;
            }

            rb.gravityScale = normalGravity;

            rb.linearVelocity = new Vector2(
                direction * speed * 0.9f,
                jumpForce
            );

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;

            return;
        }

        // -----------------------------------------------------
        // NORMAL JUMP
        // -----------------------------------------------------

        if (isGrounded || coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            isGrounded = false;

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;

            return;
        }
    }

    // =========================================================
    // MOVEMENT
    // =========================================================

    private void HandleMovement()
    {
        float targetSpeed = moveInput * speed;

        float control = isGrounded
            ? 1f
            : airControl;

        float rate;

        if (Mathf.Abs(targetSpeed) > 0.01f)
        {
            rate = acceleration * control;
        }
        else
        {
            rate = deceleration * control;
        }

        float newSpeed = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetSpeed,
            rate * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector2(
            newSpeed,
            rb.linearVelocity.y
        );
    }

    // =========================================================
    // WALL MOVEMENT
    // =========================================================

    private void HandleWallMovement()
    {
        bool touchingWall =
            wallLeft ||
            wallRight;

        if (!touchingWall)
        {
            rb.gravityScale = normalGravity;
            return;
        }

        if (isGrounded)
        {
            rb.gravityScale = normalGravity;
            return;
        }

        // -----------------------------------------------------
        // WALL CLIMB
        // -----------------------------------------------------

        if (grabPressed)
        {
            rb.gravityScale = 0f;

            float climbVelocity =
                verticalInput * climbSpeed;

            if (!allowWallClimbDown)
            {
                climbVelocity = Mathf.Max(
                    climbVelocity,
                    0f
                );
            }

            rb.linearVelocity = new Vector2(
                0f,
                climbVelocity
            );

            return;
        }

        // -----------------------------------------------------
        // WALL SLIDE
        // -----------------------------------------------------

        rb.gravityScale =
            normalGravity * 0.35f;

        if (rb.linearVelocity.y < -wallSlideSpeed)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                -wallSlideSpeed
            );
        }
    }

    // =========================================================
    // DASH
    // =========================================================

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        float direction = moveInput;

        if (Mathf.Abs(direction) < 0.01f)
        {
            if (sr != null)
            {
                direction = sr.flipX
                    ? -1f
                    : 1f;
            }
            else
            {
                direction =
                    transform.localScale.x >= 0f
                    ? 1f
                    : -1f;
            }
        }

        rb.gravityScale = 0f;

        rb.linearVelocity = new Vector2(
            direction * dashSpeed,
            0f
        );

        yield return new WaitForSeconds(
            dashDuration
        );

        if (this == null)
            yield break;

        isDashing = false;

        rb.gravityScale = normalGravity;

        // -----------------------------------------------------
        // UM DASH POR SALTO
        // -----------------------------------------------------

        if (oneDashPerAirTime && !isGrounded)
        {
            dashCoroutine = null;
            yield break;
        }

        // -----------------------------------------------------
        // COOLDOWN
        // -----------------------------------------------------

        dashCooldownCounter = dashCooldown;

        yield return new WaitForSeconds(
            dashCooldown
        );

        if (this != null)
        {
            canDash = true;
            dashCoroutine = null;
        }
    }

    // =========================================================
    // DASH COOLDOWN
    // =========================================================

    private void UpdateDashCooldown()
    {
        if (dashCooldownCounter <= 0f)
            return;

        dashCooldownCounter -= Time.deltaTime;

        if (dashCooldownCounter <= 0f)
        {
            dashCooldownCounter = 0f;

            if (!oneDashPerAirTime || isGrounded)
            {
                canDash = true;
            }
        }
    }

    // =========================================================
    // LANDING
    // =========================================================

    private void UpdateLanding()
    {
        justLanded = false;

        if (!wasGrounded && isGrounded)
        {
            justLanded = true;

            landingTimer = 0.12f;

            // Recupera o dash ao tocar no chão.
            if (oneDashPerAirTime)
            {
                canDash = true;
            }
        }

        if (landingTimer > 0f)
        {
            landingTimer -= Time.deltaTime;

            if (landingTimer > 0f)
            {
                justLanded = true;
            }
        }

        wasGrounded = isGrounded;
    }

    // =========================================================
    // VERTICAL STATE
    // =========================================================

    private void UpdateVerticalState()
    {
        float velocityY =
            rb.linearVelocity.y;

        isRising =
            !isGrounded &&
            velocityY > 0.2f;

        isFalling =
            !isGrounded &&
            velocityY < -0.2f;
    }

    // =========================================================
    // FLIP
    // =========================================================

    private void HandleFlip()
    {
        if (sr == null)
            return;

        if (moveInput > 0f)
        {
            sr.flipX = false;
        }
        else if (moveInput < 0f)
        {
            sr.flipX = true;
        }
    }

    // =========================================================
    // ANIMATIONS
    // =========================================================

    private void HandleAnimations()
    {
        if (anim == null)
            return;

        float horizontalSpeed =
            Mathf.Abs(rb.linearVelocity.x);

        float verticalVelocity =
            rb.linearVelocity.y;

        bool idle =
            horizontalSpeed <= 0.1f &&
            isGrounded &&
            !isDashing;

        bool running =
            horizontalSpeed > 0.1f &&
            isGrounded &&
            !isDashing;

        anim.SetBool(
            "isIdle",
            idle
        );

        anim.SetBool(
            "isRunning",
            running
        );

        anim.SetBool(
            "isGrounded",
            isGrounded
        );

        anim.SetBool(
            "isRising",
            isRising && !isDashing
        );

        anim.SetBool(
            "isFalling",
            isFalling && !isDashing
        );

        anim.SetBool(
            "justLanded",
            justLanded
        );

        anim.SetFloat(
            "verticalVelocity",
            verticalVelocity,
            0.05f,
            Time.deltaTime
        );
    }

    // =========================================================
    // RESPAWN
    // =========================================================

    public void Respawn()
    {
        if (isRespawning)
            return;

        StartCoroutine(
            RespawnRoutine()
        );
    }

    // =========================================================
    // RESPAWN ROUTINE
    // =========================================================

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        StopDash();

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = normalGravity;

        if (spawnPoint != null)
        {
            rb.position = spawnPoint.position;
        }
        else
        {
            Debug.LogWarning(
                "PlayerMovement: Spawn Point não foi configurado."
            );
        }

        // -----------------------------------------------------
        // RESET STATES
        // -----------------------------------------------------

        isGrounded = false;
        wasGrounded = false;

        wallLeft = false;
        wallRight = false;

        isRising = false;
        isFalling = false;

        justLanded = false;

        coyoteCounter = 0f;
        jumpBufferCounter = 0f;

        landingTimer = 0f;

        jumpPressed = false;
        dashPressed = false;
        grabPressed = false;

        dashCooldownCounter = 0f;

        canDash = true;

        // -----------------------------------------------------
        // RESET OBJECTS
        // -----------------------------------------------------

        if (objetosResetaveis != null)
        {
            foreach (ResetObject obj in objetosResetaveis)
            {
                if (obj != null)
                {
                    obj.Resetar();
                }
            }
        }

        yield return null;

        isRespawning = false;
    }

    // =========================================================
    // STOP DASH
    // =========================================================

    private void StopDash()
    {
        if (dashCoroutine != null)
        {
            StopCoroutine(dashCoroutine);
            dashCoroutine = null;
        }

        isDashing = false;
        canDash = true;
        dashCooldownCounter = 0f;

        if (rb != null)
        {
            rb.gravityScale = normalGravity;
        }
    }

    // =========================================================
    // GIZMOS
    // =========================================================

    private void OnDrawGizmosSelected()
    {
        Collider2D gizmoCollider = col;

        if (gizmoCollider == null)
        {
            gizmoCollider =
                GetComponent<Collider2D>();
        }

        if (gizmoCollider == null)
            return;

        Bounds bounds =
            gizmoCollider.bounds;

        // -----------------------------------------------------
        // GROUND CHECK
        // -----------------------------------------------------

        Gizmos.color = Color.green;

        Vector3 groundPosition =
            new Vector3(
                bounds.center.x,
                bounds.min.y - groundCheckOffset,
                0f
            );

        Vector3 groundSize =
            new Vector3(
                bounds.size.x * groundCheckWidth,
                groundCheckHeight,
                0.01f
            );

        Gizmos.DrawWireCube(
            groundPosition,
            groundSize
        );

        // -----------------------------------------------------
        // LEFT WALL
        // -----------------------------------------------------

        Gizmos.color = Color.blue;

        Vector3 leftStart =
            new Vector3(
                bounds.min.x + 0.01f,
                bounds.center.y,
                0f
            );

        Gizmos.DrawLine(
            leftStart,
            leftStart +
            Vector3.left *
            wallCheckDistance
        );

        // -----------------------------------------------------
        // RIGHT WALL
        // -----------------------------------------------------

        Vector3 rightStart =
            new Vector3(
                bounds.max.x - 0.01f,
                bounds.center.y,
                0f
            );

        Gizmos.DrawLine(
            rightStart,
            rightStart +
            Vector3.right *
            wallCheckDistance
        );
    }
}
