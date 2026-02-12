using UnityEngine;

/// <summary>
/// Quản lý tiến triển độ khó của trò chơi theo thời gian
/// </summary>
public class DifficultyManager : MonoBehaviour
{
    [Header("Cài đặt Độ Khó")]
    [Tooltip("Tăng tốc độ kẻ thù bao nhiêu mỗi giây")]
    public float enemySpeedIncreasePerSecond = 0.01f;

    [Tooltip("Tăng tốc độ bắn của kẻ thù bao nhiêu mỗi giây")]
    public float enemyFireRateIncreasePerSecond = 0.005f;

    [Tooltip("Bội số độ khó tối đa")]
    public float maxDifficultyMultiplier = 3f;

    private float gameStartTime;
    private float currentDifficultyMultiplier = 1f;

    public static DifficultyManager instance = null;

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

    private void Start()
    {
        gameStartTime = Time.time;
    }

    private void Update()
    {
        UpdateDifficulty();
    }

    /// <summary>
    /// Cập nhật độ khó dựa trên thời gian trôi qua
    /// </summary>
    private void UpdateDifficulty()
    {
        float elapsedTime = Time.time - gameStartTime;
        
        // Tính bội số độ khó hiện tại
        currentDifficultyMultiplier = 1f + (elapsedTime * enemySpeedIncreasePerSecond);
        currentDifficultyMultiplier = Mathf.Min(currentDifficultyMultiplier, maxDifficultyMultiplier);
    }

    /// <summary>
    /// Lấy bội số độ khó hiện tại
    /// </summary>
    public static float GetDifficultyMultiplier()
    {
        return instance != null ? instance.currentDifficultyMultiplier : 1f;
    }

    /// <summary>
    /// Lấy thời gian trôi qua kể từ khi bắt đầu trò chơi
    /// </summary>
    public static float GetElapsedGameTime()
    {
        if (instance == null) return 0f;
        return Time.time - instance.gameStartTime;
    }
}
