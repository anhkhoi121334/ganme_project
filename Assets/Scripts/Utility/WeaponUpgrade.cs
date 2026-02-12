using UnityEngine;

/// <summary>
/// Hệ thống nâng cấp vũ khí cơ bản
/// </summary>
public class WeaponUpgrade : MonoBehaviour
{
    [Header("Cài Đặt Nâng Cấp")]
    [Tooltip("Mức nâng cấp hiện tại")]
    public int currentLevel = 1;

    [Tooltip("Mức nâng cấp tối đa")]
    public int maxLevel = 5;

    [Tooltip("Tăng sát thương mỗi level (%)")]
    public float damageIncreasePerLevel = 10f;

    [Tooltip("Tăng tốc độ bắn mỗi level (%)")]
    public float fireRateIncreasePerLevel = 5f;

    private ShootingController shootingController;
    private int baseDamage;
    private float baseFireRate;

    private void Start()
    {
        shootingController = GetComponent<ShootingController>();
        
        // Lấy base damage
        if (shootingController != null && shootingController.projectilePrefab != null)
        {
            PooledProjectile projectile = shootingController.projectilePrefab.GetComponent<PooledProjectile>();
            if (projectile != null)
            {
                baseDamage = projectile.damageAmount;
            }
            else
            {
                Debug.LogWarning("⚠ Projectile prefab không có PooledProjectile component!");
                baseDamage = 1; // Giá trị mặc định
            }
            baseFireRate = shootingController.fireRate;
        }
        else
        {
            Debug.LogWarning("⚠ Không tìm thấy ShootingController hoặc projectilePrefab!");
            baseDamage = 1; // Giá trị mặc định
            baseFireRate = 0.05f; // Giá trị mặc định
        }

        ApplyUpgrades();
    }

    /// <summary>
    /// Nâng cấp vũ khí lên level tiếp theo
    /// </summary>
    public void Upgrade()
    {
        if (currentLevel < maxLevel)
        {
            currentLevel++;
            ApplyUpgrades();
            Debug.Log($"⬆ Nâng cấp lên level {currentLevel}!");
        }
        else
        {
            Debug.Log("⚠ Đã đạt mức nâng cấp tối đa!");
        }
    }

    /// <summary>
    /// Áp dụng các nâng cấp hiện tại
    /// </summary>
    private void ApplyUpgrades()
    {
        if (shootingController == null || shootingController.projectilePrefab == null)
            return;

        PooledProjectile projectile = shootingController.projectilePrefab.GetComponent<PooledProjectile>();
        if (projectile != null)
        {
            // Tính toán sát thương với nâng cấp
            float damageMultiplier = 1f + (damageIncreasePerLevel / 100f) * (currentLevel - 1);
            projectile.damageAmount = Mathf.RoundToInt(baseDamage * damageMultiplier);
        }

        // Tính toán tốc độ bắn với nâng cấp
        float fireRateMultiplier = 1f - (fireRateIncreasePerLevel / 100f) * (currentLevel - 1);
        shootingController.fireRate = baseFireRate * fireRateMultiplier;
    }

    /// <summary>
    /// Lấy level nâng cấp hiện tại
    /// </summary>
    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    /// <summary>
    /// Kiểm tra có thể nâng cấp không
    /// </summary>
    public bool CanUpgrade()
    {
        return currentLevel < maxLevel;
    }
}
