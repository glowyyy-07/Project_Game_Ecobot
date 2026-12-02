
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PowerUpUIManager : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private EcoBotController player;
    [SerializeField] private MagnetBoostController magnetController;

    [Header("Speed Boost UI")]
    [SerializeField] private GameObject speedBoostGroup;
    [SerializeField] private TMP_Text speedBoostTimerText;

    [Header("Magnet Boost UI")]
    [SerializeField] private GameObject magnetBoostGroup;
    [SerializeField] private TMP_Text magnetBoostTimerText;

    private void Start()
    {
        UpdatePowerUpUI();
    }

    private void Update()
    {
        UpdatePowerUpUI();
    }

    private void UpdatePowerUpUI()
    {
        UpdateSpeedBoostUI();
        UpdateMagnetBoostUI();
    }

    private void UpdateSpeedBoostUI()
    {
        if (player == null || speedBoostGroup == null)
            return;

        bool isActive = player.IsSpeedBoostActive;

        speedBoostGroup.SetActive(isActive);

        if (isActive && speedBoostTimerText != null)
        {
            speedBoostTimerText.text =
                player.SpeedBoostRemainingDuration.ToString("F1") + "s";
        }
    }

    private void UpdateMagnetBoostUI()
    {
        if (magnetController == null || magnetBoostGroup == null)
            return;

        bool isActive = magnetController.IsMagnetActive;

        magnetBoostGroup.SetActive(isActive);

        if (isActive && magnetBoostTimerText != null)
        {
            magnetBoostTimerText.text =
                magnetController.RemainingDuration.ToString("F1") + "s";
        }
    }
}
