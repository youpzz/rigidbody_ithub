using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float Health = 100f;

    private Enemy enemy;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0) { enabled = false; enemy.enabled = false; }
    }

    public float GetHealth() => Health;
}
