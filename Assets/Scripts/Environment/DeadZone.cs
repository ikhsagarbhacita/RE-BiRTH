using UnityEngine;

public class DeadZone : MonoBehaviour
{
    // DeadZone: area di bawah map, player jatuh ke sini bakal mati
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            player.Kill(movement != null && !movement.isGround && movement.MaxFlyEnergy > 0f && movement.CurrentFlyEnergy <= 0f ? DeathCause.FlyEnergyDepleted : DeathCause.DeadZone);
        }
    }
}