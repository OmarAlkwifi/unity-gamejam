using UnityEngine;

public class BowCombat : MonoBehaviour
{
    [Header("Arrow")]
    public GameObject arrowPrefab;
    public Transform  bowNock;

    [Header("Draw Settings")]
    public float minDrawTime   = 0.2f;
    public float maxDrawTime   = 1.2f;
    public float minArrowSpeed = 10f;
    public float maxArrowSpeed = 35f;

    [Header("Cooldown")]
    public float shootCooldown = 1f;
    float _lastShotTime = -999f;

    [Header("References")]
    public AimIndicator        aimIndicator;
    public IsometricController playerController;
    public Animator            animator;

    const string PARAM_IS_DRAWING = "IsDrawing";
    const string PARAM_FIRE       = "FireArrow";

    bool   _drawing;
    float  _drawTimer;
    Camera _cam;
    Plane  _groundPlane = new Plane(Vector3.up, Vector3.zero);

    void Awake() => _cam = Camera.main;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (ShootingZone.playerInsideZone)
                BeginDraw();
        }

        if (Input.GetMouseButtonUp(1) && _drawing) Release();

        if (_drawing)
        {
            _drawTimer = Mathf.Min(_drawTimer + Time.deltaTime, maxDrawTime);
            float t    = DrawT();
            if (aimIndicator != null)
                aimIndicator.UpdateArc(FlatFireDirection(), FireSpeed(t), t);
        }
    }

    void BeginDraw()
    {
        if (Time.time - _lastShotTime < shootCooldown) return;

        _drawing   = true;
        _drawTimer = 0f;
        if (aimIndicator != null)     aimIndicator.SetVisible(true);
        if (animator != null)         animator.SetBool(PARAM_IS_DRAWING, true);
        if (playerController != null) playerController.isAiming = true;
    }

    void Release()
    {
        _drawing      = false;
        _lastShotTime = Time.time;

        if (aimIndicator != null)     aimIndicator.SetVisible(false);
        if (animator != null)
        {
            animator.SetBool(PARAM_IS_DRAWING, false);
            animator.SetTrigger(PARAM_FIRE);
        }
        if (playerController != null) playerController.isAiming = false;

        float   t   = DrawT();
        float   spd = FireSpeed(t);
        Vector3 dir = FlatFireDirection();

        if (dir.sqrMagnitude < 0.01f) dir = transform.forward;

        Vector3 spawnPos = bowNock != null
            ? bowNock.position
            : transform.position + Vector3.up * 1.0f;

        spawnPos.y = transform.position.y + 1.0f;

        GameObject go = Instantiate(arrowPrefab, spawnPos, Quaternion.LookRotation(dir));
        Arrow arrow   = go.GetComponent<Arrow>();
        if (arrow != null) arrow.Launch(dir * spd);
    }

    float DrawT()            => Mathf.InverseLerp(minDrawTime, maxDrawTime, _drawTimer);
    float FireSpeed(float t) => Mathf.Lerp(minArrowSpeed, maxArrowSpeed, t);

    Vector3 FlatFireDirection()
    {
        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);
        if (_groundPlane.Raycast(ray, out float dist))
        {
            Vector3 origin = transform.position;
            Vector3 target = ray.GetPoint(dist);
            Vector3 dir    = target - origin;
            dir.y          = 0f;
            return dir.normalized;
        }
        return transform.forward;
    }
}