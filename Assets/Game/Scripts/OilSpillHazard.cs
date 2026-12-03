
using UnityEngine;

public class OilSpillHazard : MonoBehaviour
{
    [Header("Oil Spill Settings")]
    [SerializeField] private float slowDuration = 3f;

    [SerializeField, Range(0.1f, 1f)]
    private float slowMultiplier = 0.5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Hanya collider utama Eco-Bot yang dapat memicu Hazard.
        EcoBotController player =
            other.GetComponent<EcoBotController>();

        if (player == null)
            return;

        player.ApplyOilSlow(
            slowDuration,
            slowMultiplier
        );

        Debug.Log(
            "Eco-Bot terkena Oil Spill! " +
            "Kecepatan berkurang selama " +
            slowDuration + " detik."
        );
    }
}
