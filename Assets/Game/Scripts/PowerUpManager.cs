using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private EcoBotGameManager gameManager;

    [Header("Add Time Settings")]
    [SerializeField] private float additionalTime = 15f;

    [Header("Speed Boost Settings")]
    [SerializeField] private float speedBoostDuration = 7f;
    [SerializeField] private float speedBoostMultiplier = 1.5f;

    [Header("Magnet Boost Settings")]
    [SerializeField] private float magnetDuration = 7f;
    [SerializeField] private float magnetRange = 3f;

    public bool ActivatePowerUp(
        PowerUpType type,
        EcoBotController player)
    {
        if (player == null)
            return false;

        if (gameManager == null)
        {
            Debug.LogError("EcoBotGameManager belum dihubungkan!");
            return false;
        }

        if (gameManager.IsGameOver || gameManager.HasWon)
            return false;

        switch (type)
        {
            case PowerUpType.AddTime:
                gameManager.AddTime(additionalTime);
                return true;

            case PowerUpType.SpeedBoost:
                player.ApplySpeedBoost(
                    speedBoostDuration,
                    speedBoostMultiplier
                );
                return true;

            case PowerUpType.MagnetBoost:

                MagnetBoostController magnet =
                    player.GetComponent<MagnetBoostController>();

                if (magnet == null)
                {
                    Debug.LogError(
                        "MagnetBoostController belum dipasang pada Eco-Bot!"
                    );

                    return false;
                }

                magnet.ActivateMagnet(
                    magnetDuration,
                    magnetRange
                );

                return true;

            default:
                return false;
        }
    }
}
