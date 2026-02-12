using UnityEngine;
using System.Collections;

/// <summary>
/// Quản lý hiệu ứng rung màn hình
/// </summary>
public class ScreenShake : MonoBehaviour
{
    [Header("Cài Đặt Rung")]
    [Tooltip("Độ lớn rung")]
    public float shakeMagnitude = 0.1f;

    [Tooltip("Thời lượng rung (giây)")]
    public float shakeDuration = 0.1f;

    private Vector3 originalPosition;
    private Camera mainCamera;

    public static ScreenShake instance = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    /// <summary>
    /// Kích hoạt hi ệu ứng rung
    /// </summary>
    public static void Shake(float magnitude = 0f, float duration = 0f)
    {
        if (instance == null) return;

        float finalMagnitude = magnitude > 0 ? magnitude : instance.shakeMagnitude;
        float finalDuration = duration > 0 ? duration : instance.shakeDuration;

        instance.StartCoroutine(instance.ShakeCoroutine(finalMagnitude, finalDuration));
    }

    /// <summary>
    /// Coroutine để rung màn hình
    /// </summary>
    private IEnumerator ShakeCoroutine(float magnitude, float duration)
    {
        originalPosition = mainCamera.transform.localPosition;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            mainCamera.transform.localPosition = originalPosition + new Vector3(x, y, 0);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        mainCamera.transform.localPosition = originalPosition;
    }
}
