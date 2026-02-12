using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý trạng thái tạm dừng của trò chơi
/// </summary>
public class PauseManager : MonoBehaviour
{
    [Header("UI Tạm Dừng")]
    [Tooltip("Panel UI tạm dừng")]
    public GameObject pauseMenuPanel;

    private bool isPaused = false;

    public static PauseManager instance = null;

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
        // Nhấn ESC để tạm dừng/tiếp tục
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    /// <summary>
    /// Tạm dừng trò chơi
    /// </summary>
    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f; // Dừng thời gian

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }

        Debug.Log("⏸ Trò chơi đã tạm dừng");
    }

    /// <summary>
    /// Tiếp tục trò chơi
    /// </summary>
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f; // Khôi phục thời gian

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }

        Debug.Log("▶ Trò chơi đã tiếp tục");
    }

    /// <summary>
    /// Quay lại menu chính
    /// </summary>
    public void QuitToMenu()
    {
        if (isPaused)
        {
            Resume(); // Khôi phục thời gian trước khi thoát
        }
        SceneManager.LoadScene(0); // Load scene đầu tiên (menu)
    }

    /// <summary>
    /// Kiểm tra trạng thái tạm dừng
    /// </summary>
    public static bool IsPaused()
    {
        return instance != null && instance.isPaused;
    }

    /// <summary>
    /// Thoát game hoàn toàn
    /// </summary>
    public void QuitGame()
    {
        if (isPaused)
        {
            Resume();
        }

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
