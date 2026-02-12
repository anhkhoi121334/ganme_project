using UnityEngine;

/// <summary>
/// Power-up tăng sát thương projectile
/// </summary>
public class DamageBoostPowerUp : PowerUp
{
    [Header("Cài đặt Tăng Sát Thương")]
    [Tooltip("Bội số sát thương")]
    public float damageMultiplier = 2f;

    private ShootingController playerShooting;
    private int originalDamage;

    public override void Activate(GameObject player)
    {
        playerShooting = player.GetComponent<ShootingController>();
        
        if (playerShooting != null && playerShooting.projectilePrefab != null)
        {
            PooledProjectile projectile = playerShooting.projectilePrefab.GetComponent<PooledProjectile>();
            if (projectile != null)
            {
                originalDamage = projectile.damageAmount;
                projectile.damageAmount = Mathf.RoundToInt(projectile.damageAmount * damageMultiplier);
            }
        }

        base.Activate(player);
    }

    public override void Deactivate(GameObject player)
    {
        if (playerShooting != null && playerShooting.projectilePrefab != null)
        {
            PooledProjectile projectile = playerShooting.projectilePrefab.GetComponent<PooledProjectile>();
            if (projectile != null)
            {
                projectile.damageAmount = originalDamage;
            }
        }
    }
}
