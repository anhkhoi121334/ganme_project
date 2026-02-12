using UnityEngine;

/// <summary>
/// Power-up tăng tốc độ di chuyển của người chơi
/// </summary>
public class SpeedBoostPowerUp : PowerUp
{
    [Header("Cài đặt Tăng Tốc Độ")]
    [Tooltip("Bội số tốc độ")]
    public float speedMultiplier = 1.5f;

    private DirectionalMover playerMover;
    private float originalSpeed;

    public override void Activate(GameObject player)
    {
        playerMover = player.GetComponent<DirectionalMover>();
        
        if (playerMover != null)
        {
            originalSpeed = playerMover.speed;
            playerMover.speed *= speedMultiplier;
        }

        base.Activate(player);
    }

    public override void Deactivate(GameObject player)
    {
        if (playerMover != null)
        {
            playerMover.speed = originalSpeed;
        }
    }
}
