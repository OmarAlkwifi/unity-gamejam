using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class IsometricController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed       = 6f;
    public float sprintSpeed     = 11f;
    public float crouchSpeed     = 3f;
    public float acceleration    = 20f;
    public float deceleration    = 25f;

    [Header("Jump")]
    public float jumpForce       = 8f;
    public float riseGravity     = 2.5f;
    public float fallGravity     = 5f;
    public float groundCheckDist = 0.12f;
    public LayerMask groundMask;

    [Header("Dash")]
    public float dashSpeed       = 22f;
    public float dashDuration    = 0.18f;
    public float dashCooldown    = 0.8f;

    [Header("Slide")]
    public float slideInitSpeed  = 13f;
    public float slideDuration   = 0.55f;
    public float slideCooldown   = 1.0f;
    public float crouchHeight    = 0.9f;
    public float standHeight     = 1.8f;

    [Header("Camera")]
    public Transform cameraTransform;

    [HideInInspector] public Vector2 moveInput;
    [HideInInspector] public float   currentSpeed;
    [HideInInspector] public bool    isGrounded;
    [HideInInspector] public bool    isSprinting;
    [HideInInspector] public bool    isCrouching;
    [HideInInspector] public bool    isSliding;
    [HideInInspector] public bool    isDashing;
    [HideInInspector] public bool    isAiming;
    [HideInInspector] public bool    isJumping;
    [HideInInspector] public bool    isDoubleJumping;

  
    Rigidbody   _rb;
    CapsuleCollider _col;
    Camera      _cam;

    int   _jumpCount;
    float _dashTimer;
    float _dashCooldownTimer;
    float _slideTimer;
    float _slideCooldownTimer;
    Vector3 _slideDir;
    Vector3 _velocity;


    Plane _groundPlane = new Plane(Vector3.up, Vector3.zero);

    void Awake()
    {
        _rb  = GetComponent<Rigidbody>();
        _col = GetComponent<CapsuleCollider>();
        _cam = Camera.main;
        _rb.freezeRotation = true;
        if (_col) { _col.height = standHeight; _col.center = Vector3.up * standHeight * 0.5f; }
    }

    void Update()
    {
        GatherInput();
        HandleFacing();
        HandleJumpInput();
        HandleDashInput();
        HandleSlideInput();
    }

    void FixedUpdate()
    {
        CheckGround();
        if      (isDashing)  TickDash();
        else if (isSliding)  TickSlide();
        else                 TickMove();
        ApplyGravity();
    }

    void GatherInput()
    {
        moveInput  = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        isSprinting = Input.GetKey(KeyCode.LeftShift) && !isCrouching;
    }

    void HandleFacing()
    {
        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
        if (_groundPlane.Raycast(ray, out float dist))
        {
            Vector3 target = ray.GetPoint(dist);
            Vector3 dir    = target - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    void HandleJumpInput()
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;
        if (isGrounded && _jumpCount == 0)       DoJump(false);
        else if (!isGrounded && _jumpCount == 1) DoJump(true);
    }

    void DoJump(bool isDouble)
    {
        Vector3 v = _rb.linearVelocity;
        v.y = jumpForce;
        _rb.linearVelocity = v;
        _jumpCount++;
        isJumping       = !isDouble;
        isDoubleJumping =  isDouble;
    }

    void HandleDashInput()
    {
        _dashCooldownTimer = Mathf.Max(0, _dashCooldownTimer - Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Q) && _dashCooldownTimer <= 0f && !isSliding)
        {
            isDashing          = true;
            _dashTimer         = dashDuration;
            _dashCooldownTimer = dashCooldown;
        }
    }

    void TickDash()
    {
        _dashTimer -= Time.fixedDeltaTime;
        Vector3 dir = CamRelativeDir(moveInput);
        if (dir.sqrMagnitude < 0.01f) dir = transform.forward;
        _rb.linearVelocity = dir.normalized * dashSpeed;
        if (_dashTimer <= 0f)
        {
            isDashing = false;
            _rb.linearVelocity = dir.normalized * walkSpeed;
        }
    }

    void HandleSlideInput()
    {
        _slideCooldownTimer = Mathf.Max(0, _slideCooldownTimer - Time.deltaTime);
        bool crouchKey = Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl);

        if (!isSliding)
            isCrouching = crouchKey && isGrounded;

        if (crouchKey && isSprinting && isGrounded && _slideCooldownTimer <= 0f && !isSliding && !isDashing)
        {
            isSliding           = true;
            isCrouching         = true;
            _slideTimer         = slideDuration;
            _slideCooldownTimer = slideCooldown;
            _slideDir           = CamRelativeDir(moveInput);
            if (_slideDir.sqrMagnitude < 0.01f) _slideDir = transform.forward;
            _slideDir.Normalize();
            SetCrouchCollider(true);
        }

        if (isSliding && !crouchKey) EndSlide();
    }

    void TickSlide()
    {
        _slideTimer -= Time.fixedDeltaTime;
        float t     = 1f - (_slideTimer / slideDuration);
        float spd   = Mathf.Lerp(slideInitSpeed, crouchSpeed, t);
        _rb.linearVelocity = new Vector3(_slideDir.x * spd, _rb.linearVelocity.y, _slideDir.z * spd);
        if (_slideTimer <= 0f) EndSlide();
    }

    void EndSlide()
    {
        isSliding   = false;
        isCrouching = false;
        SetCrouchCollider(false);
    }

    void SetCrouchCollider(bool crouching)
    {
        if (!_col) return;
        _col.height = crouching ? crouchHeight : standHeight;
        _col.center = Vector3.up * _col.height * 0.5f;
    }

  
    void TickMove()
{
    if (isAiming)
    {
        
        currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * Time.fixedDeltaTime);
        Vector3 hVel = _rb.linearVelocity;
        hVel.x = Mathf.MoveTowards(hVel.x, 0f, deceleration * Time.fixedDeltaTime);
        hVel.z = Mathf.MoveTowards(hVel.z, 0f, deceleration * Time.fixedDeltaTime);
        _rb.linearVelocity = hVel;
        return;
    }

    Vector3 dir    = CamRelativeDir(moveInput);
    float   target = 0f;
    if (dir.sqrMagnitude > 0.01f)
        target = isCrouching ? crouchSpeed : (isSprinting ? sprintSpeed : walkSpeed);

    float accel = (target > currentSpeed) ? acceleration : deceleration;
    currentSpeed = Mathf.MoveTowards(currentSpeed, target, accel * Time.fixedDeltaTime);

    Vector3 hVelocity = dir.normalized * currentSpeed;
    _rb.linearVelocity = new Vector3(hVelocity.x, _rb.linearVelocity.y, hVelocity.z);
}

    void ApplyGravity()
    {
        if (isGrounded && _rb.linearVelocity.y < 0f) return;
        float mult = (_rb.linearVelocity.y > 0f) ? riseGravity : fallGravity;
        _rb.AddForce(Vector3.down * Physics.gravity.magnitude * mult, ForceMode.Acceleration);
    }

    void CheckGround()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics.CheckSphere(
            transform.position + Vector3.down * (_col ? _col.height * 0.5f - 0.05f : 0.9f),
            groundCheckDist, groundMask);

        if (isGrounded)
        {
            _jumpCount      = 0;
            isJumping       = false;
            isDoubleJumping = false;
        }
    }

    Vector3 CamRelativeDir(Vector2 input)
    {
        if (input.sqrMagnitude < 0.01f) return Vector3.zero;
        Transform cam = cameraTransform ? cameraTransform : Camera.main.transform;
        Vector3 fwd   = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 rgt   = Vector3.ProjectOnPlane(cam.right,   Vector3.up).normalized;
        return (fwd * input.y + rgt * input.x).normalized;
    }
}