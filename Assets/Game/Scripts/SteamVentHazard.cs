using System.Collections;
using UnityEngine;

public class SteamVentHazard : MonoBehaviour
{
    [Header("Steam References")]
    [SerializeField] private GameObject steamSmoke;
    [SerializeField] private Collider2D steamTrigger;

    [Header("Steam Cycle Settings")]
    [SerializeField] private float activeDuration = 2f;
    [SerializeField] private float inactiveDuration = 3f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float knockbackDuration = 0.35f;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip steamHissClip;

    private bool isSteamActive;

    private void Awake()
    {
        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        SetSteamActive(false);
        StartCoroutine(SteamCycle());
    }

    private IEnumerator SteamCycle()
    {
        while (true)
        {
            // Fase berhenti.
            SetSteamActive(false);
            yield return new WaitForSeconds(inactiveDuration);

            // Fase semburan.
            SetSteamActive(true);
            yield return new WaitForSeconds(activeDuration);
        }
    }

    private void SetSteamActive(bool active)
    {
        isSteamActive = active;

        if (steamSmoke != null)
            steamSmoke.SetActive(active);

        if (steamTrigger != null)
            steamTrigger.enabled = active;

        if (active && sfxSource != null && steamHissClip != null)
            sfxSource.PlayOneShot(steamHissClip);

        Debug.Log(
            active
                ? "Steam Vent: SEMBURAN AKTIF"
                : "Steam Vent: SEMBURAN BERHENTI"
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isSteamActive)
            return;

        EcoBotController player =
            other.GetComponentInParent<EcoBotController>();

        if (player == null)
            return;

        Vector2 direction =
            (player.transform.position - transform.position).normalized;

        player.ApplySteamKnockback(
            direction,
            knockbackForce,
            knockbackDuration
        );
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        isSteamActive = false;

        if (steamSmoke != null)
            steamSmoke.SetActive(false);

        if (steamTrigger != null)
            steamTrigger.enabled = false;
    }
}