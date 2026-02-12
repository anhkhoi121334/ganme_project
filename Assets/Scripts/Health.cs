using UnityEngine;

/// <summary>
/// Thành phần sức khỏe cơ sở cho bất kỳ thực thể nào có thể nhận sát thương
/// </summary>
public class Health : MonoBehaviour
{
    [Header("Cài đặt Sức khỏe")]
    [Tooltip("Điểm sức khỏe tối đa")]
    public int maxHealth = 10;

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    /// <summary>
    /// Áp dụng sát thương cho thực thể này
    /// </summary>
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // Kích hoạt phản hồi hình ảnh (ví dụ: nhấp nháy, rung)
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // Hiệu ứng rung màn hình
        ScreenShake.Shake();

        // Hiệu ứng nhấp nháy
        HitFlash hitFlash = GetComponent<HitFlash>();
        if (hitFlash != null)
        {
            hitFlash.Flash();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Chữa lành thực thể này
    /// </summary>
    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    /// <summary>
    /// Lấy sức khỏe hiện tại
    /// </summary>
    public int GetCurrentHealth() => currentHealth;

    /// <summary>
    /// Lấy phần trăm sức khỏe (0-1)
    /// </summary>
    public float GetHealthPercentage() => (float)currentHealth / maxHealth;

    /// <summary>
    /// Gọi khi thực thể chết
    /// </summary>
    protected virtual void Die()
    {
        OnDeath?.Invoke();
        Destroy(gameObject);
    }

    // Các sự kiện
    public delegate void HealthChangeDelegate(int currentHealth, int maxHealth);
    public delegate void DeathDelegate();

    public event HealthChangeDelegate OnHealthChanged;
    public event DeathDelegate OnDeath;
}
