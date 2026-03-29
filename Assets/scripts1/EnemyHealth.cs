using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    void Start()
    {
        Debug.Log($"[EnemyHealth] {gameObject.name} registered");
        EnemyManager.Instance.RegisterEnemy(this);
    }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitDirection)
    {
        Debug.Log($"[EnemyHealth] {gameObject.name} took {amount} damage — dying");
        Die();
    }

    void Die()
    {
        Debug.Log($"[EnemyHealth] {gameObject.name} destroyed");
        EnemyManager.Instance.EnemyDied(this);
        Destroy(gameObject);
    }
}