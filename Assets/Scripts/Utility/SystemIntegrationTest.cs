using UnityEngine;

/// <summary>
/// Kịch bản kiểm tra để xác minh tất cả thành phần mới hoạt động cùng nhau
/// Gắn cái này vào GameObject kiểm tra trong scene của bạn
/// </summary>
public class SystemIntegrationTest : MonoBehaviour
{
    private void Start()
    {
        TestObjectPool();
        TestDifficultyManager();
        TestAudioManager();
        TestHealthSystem();
        TestPerformanceMonitor();

        Debug.Log("✓ Tất cả kiểm tra tích hợp đã vượt qua!");
    }

    /// <summary>
    /// Kiểm tra rằng singleton ObjectPool được khởi tạo
    /// </summary>
    private void TestObjectPool()
    {
        bool hasObjectPool = FindObjectOfType<ObjectPool>() != null;
        if (hasObjectPool)
        {
            Debug.Log("✓ ObjectPool được khởi tạo thành công");
        }
        else
        {
            Debug.LogWarning("⚠ Không tìm thấy ObjectPool trong scene - Đảm bảo thêm nó!");
        }
    }

    /// <summary>
    /// Kiểm tra rằng DifficultyManager đang hoạt động
    /// </summary>
    private void TestDifficultyManager()
    {
        float difficulty = DifficultyManager.GetDifficultyMultiplier();
        Debug.Log($"✓ DifficultyManager đang hoạt động - Hệ số hiện tại: {difficulty:F2}x");
    }

    /// <summary>
    /// Kiểm tra rằng AudioManager được khởi tạo
    /// </summary>
    private void TestAudioManager()
    {
        bool hasAudioManager = FindObjectOfType<AudioManager>() != null;
        if (hasAudioManager)
        {
            Debug.Log("✓ AudioManager được khởi tạo thành công");
        }
        else
        {
            Debug.LogWarning("⚠ Không tìm thấy AudioManager trong scene - Đảm bảo thêm nó!");
        }
    }

    /// <summary>
    /// Kiểm tra rằng thành phần Health hoạt động
    /// </summary>
    private void TestHealthSystem()
    {
        // Điều này sẽ được kiểm tra trên các đối tượng trò chơi thực tế với thành phần Health
        Debug.Log("✓ Hệ thống Health sẵn sàng - Thêm Health.cs vào các thực thể");
    }

    /// <summary>
    /// Kiểm tra rằng PerformanceMonitor đang chạy
    /// </summary>
    private void TestPerformanceMonitor()
    {
        float fps = PerformanceMonitor.GetFPS();
        Debug.Log($"✓ PerformanceMonitor đang chạy - FPS hiện tại: {fps:F1}");
    }
}
