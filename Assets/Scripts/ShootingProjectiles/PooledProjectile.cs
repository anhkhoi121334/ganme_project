using System.Collections;
using UnityEngine;

/// <summary>
/// Projectile cải tiến với hỗ trợ pooling và auto-destruction
/// </summary>
public class PooledProjectile : MonoBehaviour
{
    [Header("Chuyển động")]
    [Tooltip("Khoảng cách projectile di chuyển mỗi giây")]
    public float projectileSpeed = 3.0f;

    [Header("Tuổi thọ")]
    [Tooltip("Tuổi thọ tối đa trước khi tự động trả về pool (giây)")]
    public float maxLifetime = 10.0f;

    [Header("Sát thương")]
    [Tooltip("Sát thương projectile gây ra")]
    public int damageAmount = 1;

    private float spawnTime;

    private void OnEnable()
    {
        spawnTime = Time.time;
    }

    private void Update()
    {
        MoveProjectile();
        CheckLifetime();
    }

    /// <summary>
    /// Di chuyển projectile theo hướng nó hướng tới
    /// </summary>
    private void MoveProjectile()
    {
        transform.position = transform.position + transform.up * projectileSpeed * Time.deltaTime;
    }

    /// <summary>
    /// Kiểm tra xem projectile có vượt quá tuổi thọ tối đa không
    /// </summary>
    private void CheckLifetime()
    {
        if (Time.time - spawnTime > maxLifetime)
        {
            ReturnToPool();
        }
    }

    /// <summary>
    /// Xử lý va chạm với kẻ thù
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Health enemyHealth = collision.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damageAmount);
            }
            ReturnToPool();
        }
    }

    /// <summary>
    /// Trả projectile này về pool
    /// </summary>
    public void ReturnToPool()
    {
        ObjectPool.ReturnProjectile(gameObject);
    }
}
