using UnityEngine;

/// <summary>
/// Giám sát hiệu suất vàtối ưu hóa
/// </summary>
public class PerformanceMonitor : MonoBehaviour
{
    [Header("Giám Sát")]
    [Tooltip("Khoảng cách cập nhật cho tính toán FPS")]
    public float updateInterval = 0.5f;

    private float fps;
    private float lastUpdateTime;
    private int frameCount;

    public static PerformanceMonitor instance = null;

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

    private void Update()
    {
        frameCount++;
        
        if (Time.time - lastUpdateTime >= updateInterval)
        {
            fps = frameCount / (Time.time - lastUpdateTime);
            frameCount = 0;
            lastUpdateTime = Time.time;

            // Ghi nhật cảnh báo nếu FPS thấp
            if (fps < 30f)
            {
                Debug.LogWarning($"Low FPS detected: {fps:F1}");
            }
        }
    }

    /// <summary>
    /// Lấy FPS hiện tại
    /// </summary>
    public static float GetFPS()
    {
        return instance != null ? instance.fps : 0f;
    }

    /// <summary>
    /// Lấy lượng bộ nhớ đã dùng
    /// </summary>
    public static long GetMemoryUsage()
    {
        return System.GC.GetTotalMemory(false);
    }
}
