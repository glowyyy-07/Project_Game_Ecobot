
using UnityEngine;

public class PowerUpItem : MonoBehaviour
{
    [Header("Power-Up Information")]
    [SerializeField] private PowerUpType powerUpType;

    [Header("References")]
    [SerializeField] private PowerUpManager powerUpManager;

    private bool hasBeenCollected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasBeenCollected)
            return;

        EcoBotController player =
            other.GetComponentInParent<EcoBotController>();

        if (player == null)
            return;

        if (powerUpManager == null)
        {
            Debug.LogError(
                "PowerUpManager belum dihubungkan pada " +
                gameObject.name
            );
            return;
        }

        bool success = powerUpManager.ActivatePowerUp(
            powerUpType,
            player
        );

        if (!success)
            return;

        hasBeenCollected = true;

        Debug.Log("Power-Up diambil: " + powerUpType);

        Destroy(gameObject);
    }
}
