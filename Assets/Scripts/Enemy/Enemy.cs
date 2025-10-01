using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float Damage = 10;

    private EnemyHealth enemyHealth;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (enemyHealth.GetHealth() <= 0f) return;

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth) playerHealth.TakeDamage(Damage);
    }
}
