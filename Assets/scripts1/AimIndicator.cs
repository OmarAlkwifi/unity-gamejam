using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class AimIndicator : MonoBehaviour
{
    [Header("Line Settings")]
    public float maxRange      = 20f;
    public LayerMask hitMask;

    [Header("Visual")]
    public Color idleColor     = new Color(1f, 0.85f, 0.2f, 0.3f);
    public Color fullDrawColor = new Color(1f, 0.85f, 0.2f, 1.0f);
    public float lineWidth     = 0.04f;

    [Header("Landing Ring")]
    public GameObject landingRingPrefab;
    public float      pulseMin   = 0.8f;
    public float      pulseMax   = 1.2f;
    public float      pulseSpeed = 4f;

    LineRenderer _lr;
    GameObject   _ring;

    void Awake()
    {
        _lr               = GetComponent<LineRenderer>();
        _lr.useWorldSpace = true;
        _lr.startWidth    = lineWidth;
        _lr.endWidth      = lineWidth * 0.2f;  
        _lr.positionCount = 2;

        if (landingRingPrefab != null)
        {
            _ring = Instantiate(landingRingPrefab);
            _ring.SetActive(false);
        }
    }

    public void SetVisible(bool visible)
    {
        _lr.enabled = visible;
        if (_ring != null) _ring.SetActive(visible);
    }

    public void UpdateArc(Vector3 direction, float speed, float drawT)
    {
        // Flat direction only
        Vector3 dir    = direction;
        dir.y          = 0f;
        if (dir.sqrMagnitude < 0.01f) return;
        dir.Normalize();

        Vector3 origin = transform.position;

        float range    = Mathf.Lerp(2f, maxRange, drawT);

        Vector3 endPos;
        if (Physics.Raycast(origin, dir, out RaycastHit hit, range, hitMask))
            endPos = hit.point;
        else
            endPos = origin + dir * range;

        endPos.y   = origin.y;

        Color col        = Color.Lerp(idleColor, fullDrawColor, drawT);
        _lr.startColor   = col;
        _lr.endColor     = new Color(col.r, col.g, col.b, 0f);  
        _lr.positionCount = 2;
        _lr.SetPosition(0, origin);
        _lr.SetPosition(1, endPos);


        if (_ring != null)
        {
            _ring.transform.position = endPos + Vector3.up * 0.02f;
            float scale = (drawT >= 0.99f)
                ? Mathf.Lerp(pulseMin, pulseMax, (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f)
                : 1f;
            _ring.transform.localScale = Vector3.one * scale;
        }
    }
}