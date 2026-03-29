using UnityEngine;

public class IsometricCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Offset")]
    public float distance   = 14f;
    public float pitchAngle = 57f;
    public float yawAngle   = 45f;

    [Header("Smoothing")]
    public float followSmooth = 8f;

    Vector3    _fixedOffset;
    Quaternion _fixedRotation;

    void Awake()
    {
        float pitchRad = pitchAngle * Mathf.Deg2Rad;
        float yawRad   = yawAngle   * Mathf.Deg2Rad;

        _fixedOffset = new Vector3(
            Mathf.Sin(yawRad)   * Mathf.Cos(pitchRad),
            Mathf.Sin(pitchRad),
            Mathf.Cos(yawRad)   * Mathf.Cos(pitchRad)
        ) * distance;

        _fixedRotation = Quaternion.Euler(pitchAngle, yawAngle, 0f);
    }

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desired    = target.position + _fixedOffset;
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followSmooth);
        transform.rotation = _fixedRotation;
    }
}