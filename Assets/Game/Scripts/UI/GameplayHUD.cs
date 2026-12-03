
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayHUD : MonoBehaviour
{
    [Header("Battery")]
    [SerializeField] private Image batteryFill;
    [SerializeField] private TMP_Text batteryText;

    [Header("Timer")]
    [SerializeField] private TMP_Text timerText;

    [Header("Score")]
    [SerializeField] private TMP_Text scoreText;

    [Header("Errors")]
    [SerializeField] private Image[] errorIndicators;
    [SerializeField] private Sprite errorEmptySprite;
    [SerializeField] private Sprite errorUsedSprite;

    [Header("Inventory")]
    [SerializeField] private Image[] inventorySlots;

    [Header("Exit")]
    [SerializeField] private Image exitImage;
    [SerializeField] private Sprite lockedExitSprite;
    [SerializeField] private Sprite openExitSprite;
    [SerializeField] private TMP_Text exitText;

    [Header("Power Up")]
    [SerializeField] private GameObject powerUpGroup;
    [SerializeField] private Image powerUpIcon;
    [SerializeField] private TMP_Text powerUpName;
    [SerializeField] private TMP_Text powerUpTimer;

    private void Start()
    {
        SetBattery(100);
        SetTimer(120);
        SetScore(0);
        SetErrors(0);
        SetExitStatus(false);
        ClearInventory();
        HidePowerUp();
    }

    public void SetBattery(float value)
    {
        value = Mathf.Clamp(value, 0, 100);

        if (batteryFill != null)
            batteryFill.fillAmount = value / 100f;

        if (batteryText != null)
            batteryText.text = Mathf.RoundToInt(value) + "%";
    }

    public void SetTimer(float seconds)
    {
        seconds = Mathf.Max(0, seconds);

        int minutes = Mathf.FloorToInt(seconds / 60f);
        int remainingSeconds = Mathf.FloorToInt(seconds % 60f);

        if (timerText != null)
        {
            timerText.text =
                minutes.ToString("00") + ":" +
                remainingSeconds.ToString("00");
        }
    }

    public void SetScore(int score)
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    public void SetErrors(int errors)
    {
        errors = Mathf.Clamp(errors, 0, 3);

        if (errorIndicators == null)
            return;

        for (int i = 0; i < errorIndicators.Length; i++)
        {
            if (errorIndicators[i] == null)
                continue;

            errorIndicators[i].sprite =
                i < errors ? errorUsedSprite : errorEmptySprite;
        }
    }

    public void SetInventoryItem(int slotIndex, Sprite itemSprite)
    {
        if (inventorySlots == null)
            return;

        if (slotIndex < 0 || slotIndex >= inventorySlots.Length)
            return;

        Image slot = inventorySlots[slotIndex];

        if (slot == null)
            return;

        slot.sprite = itemSprite;
        slot.enabled = itemSprite != null;
    }

    public void ClearInventory()
    {
        if (inventorySlots == null)
            return;

        foreach (Image slot in inventorySlots)
        {
            if (slot == null)
                continue;

            slot.sprite = null;
            slot.enabled = false;
        }
    }

    public void SetExitStatus(bool unlocked)
    {
        if (exitImage != null)
        {
            exitImage.sprite = unlocked
                ? openExitSprite
                : lockedExitSprite;
        }

        if (exitText != null)
        {
            exitText.text = unlocked
                ? "PINTU TERBUKA"
                : "PINTU TERKUNCI";
        }
    }

    public void ShowPowerUp(
        Sprite icon,
        string displayName,
        float duration)
    {
        if (powerUpGroup != null)
            powerUpGroup.SetActive(true);

        if (powerUpIcon != null)
            powerUpIcon.sprite = icon;

        if (powerUpName != null)
            powerUpName.text = displayName;

        UpdatePowerUpTimer(duration);
    }

    public void UpdatePowerUpTimer(float duration)
    {
        if (powerUpTimer != null)
        {
            powerUpTimer.text =
                Mathf.Max(0, duration).ToString("0") + "s";
        }
    }

    public void HidePowerUp()
    {
        if (powerUpGroup != null)
            powerUpGroup.SetActive(false);
    }
}
