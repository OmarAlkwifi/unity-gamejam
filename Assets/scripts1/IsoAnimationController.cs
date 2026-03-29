using UnityEngine;

public class IsoAnimationController : MonoBehaviour
{
    [Header("References")]
    public IsometricController playerController;
    public Animator             animator;

    [Header("Smoothing")]
    public float smoothTime = 0.1f;

    const string PARAM_SPEED        = "Speed";
    const string PARAM_HORIZONTAL   = "Horizontal";
    const string PARAM_VERTICAL     = "Vertical";
    const string PARAM_IS_GROUNDED  = "IsGrounded";
    const string PARAM_IS_CROUCHING = "IsCrouching";
    const string PARAM_IS_SPRINTING = "IsSprinting";
    const string PARAM_IS_SLIDING   = "IsSliding";
    const string PARAM_IS_DASHING   = "IsDashing";
    const string PARAM_JUMP         = "Jump";
    const string PARAM_DOUBLE_JUMP  = "DoubleJump";

    float _smoothH, _smoothV, _smoothSpeed;
    float _velH,    _velV,    _velSpeed;
    bool  _wasGrounded;
    bool  _prevDoubleJumping;

    void Update()
    {
        if (playerController == null || animator == null) return;
        UpdateLocomotion();
        UpdateStates();
        UpdateJump();
    }

    void UpdateLocomotion()
    {
        Rigidbody rb = playerController.GetComponent<Rigidbody>();
        Vector3 worldVel = rb != null ? rb.linearVelocity : Vector3.zero;
        worldVel.y = 0f;

        
        Vector3 localVel = playerController.transform.InverseTransformDirection(worldVel);

      
        float maxSpd = playerController.isSprinting
            ? playerController.sprintSpeed
            : playerController.walkSpeed;

        if (maxSpd < 0.01f) maxSpd = 1f;

        float targetH = localVel.x / maxSpd;
        float targetV = localVel.z / maxSpd;
        float targetS = worldVel.magnitude / maxSpd;

    
        targetH = Mathf.Clamp(targetH, -1f, 1f);
        targetV = Mathf.Clamp(targetV, -1f, 1f);
        targetS = Mathf.Clamp01(targetS);

        _smoothH = Mathf.SmoothDamp(_smoothH, targetH, ref _velH, smoothTime);
        _smoothV = Mathf.SmoothDamp(_smoothV, targetV, ref _velV, smoothTime);
        _smoothSpeed = Mathf.SmoothDamp(_smoothSpeed, targetS, ref _velSpeed, smoothTime);

        animator.SetFloat(PARAM_HORIZONTAL, _smoothH);
        animator.SetFloat(PARAM_VERTICAL,   _smoothV);
        animator.SetFloat(PARAM_SPEED,      _smoothSpeed);
    }

    void UpdateStates()
    {
        animator.SetBool(PARAM_IS_GROUNDED,  playerController.isGrounded);
        animator.SetBool(PARAM_IS_CROUCHING, playerController.isCrouching);
        animator.SetBool(PARAM_IS_SPRINTING, playerController.isSprinting);
        animator.SetBool(PARAM_IS_SLIDING,   playerController.isSliding);
        animator.SetBool(PARAM_IS_DASHING,   playerController.isDashing);
    }

    void UpdateJump()
    {
        if (_wasGrounded && !playerController.isGrounded && playerController.isJumping)
            animator.SetTrigger(PARAM_JUMP);

        if (!_prevDoubleJumping && playerController.isDoubleJumping)
            animator.SetTrigger(PARAM_DOUBLE_JUMP);

        _wasGrounded       = playerController.isGrounded;
        _prevDoubleJumping = playerController.isDoubleJumping;
    }
}