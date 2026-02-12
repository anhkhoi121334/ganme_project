using UnityEngine;

/// <summary>
/// Power-up phục hồi sức khỏe của người chơi
/// </summary>
public class HealthPowerUp : PowerUp
{
    [Header("Cài đặt Phục Hồi Sức Khỏe")]
    [Tooltip("Lượng sức khỏe phục hồi")]
    public int healAmount = 25;

    public override void Activate(GameObject player)
    {
        Health playerHealth = player.GetComponent<Health>();
        
        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount);
        }

        // No timed effect for health power-up
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
