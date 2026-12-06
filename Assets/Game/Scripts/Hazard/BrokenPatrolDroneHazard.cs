using UnityEngine;

public class BrokenPatrolDroneHazard : MonoBehaviour
{
    [Header("Hazard Settings")]
    [SerializeField] private float batteryDamage = 25f;
    [SerializeField] private float stunDuration = 1.5f;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip hitClip;

    private bool hasHitPlayer;

    private void Awake()
    {
        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EcoBotController player =
            other.GetComponent<EcoBotController>();

        if (player == null || hasHitPlayer)
            return;

        EcoBotGameManager gameManager =
            FindAnyObjectByType<EcoBotGameManager>();

        if (gameManager == null)
        {
            Debug.LogWarning(
                "EcoBotGameManager tidak ditemukan!"
            );
            return;
        }

        hasHitPlayer = true;

        if (sfxSource != null && hitClip != null)
            sfxSource.PlayOneShot(hitClip);

        gameManager.ReduceBattery(batteryDamage);
        player.ApplyDroneStun(stunDuration);

        Debug.Log(
            "Eco-Bot terkena Broken Patrol Drone! " +
            "Baterai berkurang " + batteryDamage + "%."
        );
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        EcoBotController player =
            other.GetComponent<EcoBotController>();

        if (player != null)
            hasHitPlayer = false;
    }
}