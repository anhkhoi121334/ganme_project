using UnityEngine;

/// <summary>
/// Lớp cơ sở cho tất cả power-ups
/// </summary>
public abstract class PowerUp : MonoBehaviour
{
    [Header("Cài đặt Power-up")]
    [Tooltip("Thời lượng của hiệu ứng power-up (0 = vô hạn định)")]
    public float duration = 0;

    [Tooltip("Hiệu ứng hình ảnh khi thu thập")]
    public GameObject collectEffect;

    protected float activationTime;

    /// <summary>
    /// Gọi khi người chơi thu thập power-up này
    /// </summary>
    public virtual void Activate(GameObject player)
    {
        activationTime = Time.time;
        
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }

        // Apply effect based on duration
        if (duration > 0)
        {
            StartCoroutine(TimedEffect(player));
        }

        Destroy(gameObject);
    }

    /// <summary>
    /// Xử lý hiệu ứng power-up theo thời gian
    /// </summary>
    protected virtual System.Collections.IEnumerator TimedEffect(GameObject player)
    {
        yield return new WaitForSeconds(duration);
        Deactivate(player);
    }

    /// <summary>
    /// Gọi khi power-up theo thời gian hết hạn
    /// </summary>
    public virtual void Deactivate(GameObject player)
    {
        // Override in child classes
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Activate(collision.gameObject);
        }
    }
}
