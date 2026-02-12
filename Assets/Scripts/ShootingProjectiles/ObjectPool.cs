using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Quản lý Object Pool cho tái sử dụng projectile hiệu quả mà không phải Instantiate/Destroy liên tục
/// </summary>
public class ObjectPool : MonoBehaviour
{
    [Tooltip("Prefab projectile để pooling")]
    public GameObject projectilePrefab = null;
    [Tooltip("Kích thước pool ban đầu")]
    public int initialPoolSize = 50;

    private Queue<GameObject> availableProjectiles = new Queue<GameObject>();
    private HashSet<GameObject> activeProjectiles = new HashSet<GameObject>();
    private Transform poolContainer;

    private static ObjectPool instance = null;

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

        InitializePool();
    }

    /// <summary>
    /// Khởi tạo object pool với prefabs
    /// </summary>
    private void InitializePool()
    {
        // Tạo container cho những object đã pool
        poolContainer = new GameObject("ProjectilePool").transform;
        poolContainer.parent = transform;

        // Tạo projectiles ban đầu
        for (int i = 0; i < initialPoolSize; i++)
        {
            GameObject projectile = Instantiate(projectilePrefab, poolContainer);
            projectile.SetActive(false);
            availableProjectiles.Enqueue(projectile);
        }
    }

    /// <summary>
    /// Lấy projectile từ pool
    /// </summary>
    public static GameObject GetProjectile(Vector3 position, Quaternion rotation)
    {
        if (instance == null) return null;

        GameObject projectile;

        // Nếu không có projectile nào, tạo cái mới
        if (instance.availableProjectiles.Count == 0)
        {
            projectile = Instantiate(instance.projectilePrefab, instance.poolContainer);
        }
        else
        {
            projectile = instance.availableProjectiles.Dequeue();
        }

        projectile.transform.position = position;
        projectile.transform.rotation = rotation;
        projectile.SetActive(true);
        instance.activeProjectiles.Add(projectile);

        return projectile;
    }

    /// <summary>
    /// Trả projectile về pool
    /// </summary>
    public static void ReturnProjectile(GameObject projectile)
    {
        if (instance == null) return;

        if (instance.activeProjectiles.Contains(projectile))
        {
            instance.activeProjectiles.Remove(projectile);
        }

        projectile.SetActive(false);
        instance.availableProjectiles.Enqueue(projectile);
    }

    /// <summary>
    /// Lấy thống kê pool
    /// </summary>
    public static void GetPoolStats(out int available, out int active)
    {
        available = instance != null ? instance.availableProjectiles.Count : 0;
        active = instance != null ? instance.activeProjectiles.Count : 0;
    }
}
