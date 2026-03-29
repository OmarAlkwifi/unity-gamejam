using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Arrow : MonoBehaviour
{
    [Header("Damage")]
    public float baseDamage   = 10f;
    public float speedDamageK = 0.5f;

    [Header("Layers")]
    public LayerMask wallMask;

    Rigidbody _rb;
    bool      _hit;

    void Awake()
    {
        _rb                        = GetComponent<Rigidbody>();
        _rb.useGravity             = false;
        _rb.interpolation          = RigidbodyInterpolation.Interpolate;
        _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        _rb.constraints            = RigidbodyConstraints.FreezePositionY
                                   | RigidbodyConstraints.FreezeRotation;
    }

    public void Launch(Vector3 velocity)
    {
        velocity.y         = 0f;
        _rb.linearVelocity = velocity;
        transform.rotation = Quaternion.LookRotation(velocity);
        Debug.Log($"[Arrow] Launched flat with velocity {velocity}");
    }

    void OnCollisionEnter(Collision col)
    {
        if (_hit) return;
        Debug.Log($"[Arrow] Hit: {col.gameObject.name}");

        if (((1 << col.gameObject.layer) & wallMask) != 0)
        {
            _hit = true;
            _rb.linearVelocity = Vector3.zero;
            _rb.isKinematic    = true;
            Destroy(gameObject, 0.5f);
            return;
        }

        IDamageable target = col.collider.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            float impactSpeed = col.relativeVelocity.magnitude;
            float damage      = baseDamage + impactSpeed * speedDamageK;
            target.TakeDamage(damage, col.contacts[0].point, transform.forward);
            _hit = true;
            Destroy(gameObject);
            return;
        }

        _hit = true;
        _rb.linearVelocity = Vector3.zero;
        _rb.isKinematic    = true;
        Destroy(gameObject, 0.5f);
    }

    void OnTriggerEnter(Collider col)
    {
        if (_hit) return;
        IDamageable target = col.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            target.TakeDamage(baseDamage, transform.position, transform.forward);
            _hit = true;
            Destroy(gameObject);
        }
    }
}