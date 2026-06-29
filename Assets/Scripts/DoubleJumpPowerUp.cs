using UnityEngine;

public class DoubleJumpPowerUp : PowerUpBase
{
    protected override void ApplyEffect(PlayerController player)
    {
        if (player != null)
        {
            player.ActivarDobleSalto(); // activa la habilidad
            HUDController hud = FindObjectOfType<HUDController>();
            if (hud != null) hud.MostrarPowerUp("DOBLE SALTO");
        }
    }
}
