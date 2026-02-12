using UnityEngine;
using System.Collections;

/// <summary>
/// Hệ thống combo theo dõi các lần giết liên tiếp
/// </summary>
public class ComboSystem : MonoBehaviour
{
    [Header("Cài Đặt Combo")]
    [Tooltip("Thời gian tối đa giữa các lần giết để tính là combo (giây)")]
    public float comboTimeWindow = 3f;

    [Tooltip("Số điểm nhân với mỗi level combo")]
    public int baseComboMultiplier = 10;

    [Tooltip("Hiển thị khi combo kích hoạt")]
    public GameObject comboDisplayPrefab;

    private int currentCombo = 0;
    private float lastKillTime;

    public static ComboSystem instance = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Gọi khi một kẻ thù bị giết
    /// </summary>
    public static void OnEnemyKilled(int baseScore)
    {
        if (instance == null) return;

        float timeSinceLastKill = Time.time - instance.lastKillTime;

        // Kiểm tra nếu combo vẫn còn hiệu lực
        if (timeSinceLastKill <= instance.comboTimeWindow && instance.currentCombo > 0)
        {
            instance.currentCombo++;
        }
        else
        {
            instance.currentCombo = 1;
        }

        instance.lastKillTime = Time.time;
        instance.ApplyComboBonus(baseScore);
        instance.DisplayCombo();

        if (instance.currentCombo > 1)
        {
            Debug.Log($"🔥 COMBO x{instance.currentCombo}!");
        }
    }

    /// <summary>
    /// Áp dụng bonus điểm từ combo
    /// </summary>
    private void ApplyComboBonus(int baseScore)
    {
        int bonusScore = baseScore * currentCombo;
        GameManager.AddScore(bonusScore);
    }

    /// <summary>
    /// Hiển thị UI combo
    /// </summary>
    private void DisplayCombo()
    {
        if (comboDisplayPrefab != null && currentCombo > 1)
        {
            GameObject comboDisplay = Instantiate(comboDisplayPrefab, transform.position, Quaternion.identity);
            // Có thể thêm text component để hiển thị combo count
        }
    }

    /// <summary>
    /// Lấy combo hiện tại
    /// </summary>
    public static int GetCurrentCombo()
    {
        return instance != null ? instance.currentCombo : 0;
    }

    /// <summary>
    /// Reset combo
    /// </summary>
    public static void ResetCombo()
    {
        if (instance != null)
        {
            instance.currentCombo = 0;
            instance.lastKillTime = 0;
        }
    }
}
