using UnityEngine;
using System.Collections;

/// <summary>
/// Xử lý hiệu ứng nhấp nháy khi bị đánh
/// </summary>
public class HitFlash : MonoBehaviour
{
    [Header("Cài Đặt Nhấp Nháy")]
    [Tooltip("Độ nhanh nhấp nháy")]
    public float flashSpeed = 10f;

    [Tooltip("Màu nhấp nháy")]
    public Color flashColor = Color.red;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isFlashing = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    /// <summary>
    /// Bắt đầu hiệu ứng nhấp nháy
    /// </summary>
    public void Flash(float duration = 0.2f)
    {
        if (spriteRenderer == null) return;
        StartCoroutine(FlashCoroutine(duration));
    }

    /// <summary>
    /// Coroutine nhấp nháy
    /// </summary>
    private IEnumerator FlashCoroutine(float duration)
    {
        if (isFlashing) yield break;

        isFlashing = true;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float t = Mathf.Sin(elapsedTime * flashSpeed * Mathf.PI) * 0.5f + 0.5f;
            spriteRenderer.color = Color.Lerp(originalColor, flashColor, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        spriteRenderer.color = originalColor;
        isFlashing = false;
    }
}
