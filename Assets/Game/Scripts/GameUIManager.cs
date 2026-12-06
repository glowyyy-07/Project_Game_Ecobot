
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreText;

    [Header("Error UI")]
    [SerializeField] private Image[] errorIndicators;
    [SerializeField] private Sprite emptySprite;
    [SerializeField] private Sprite crossSprite;

    [Header("Battery UI")]
    [SerializeField] private Image batteryBarFill;
    [SerializeField] private TMP_Text batteryPercentage;

    [Header("Timer UI")]
    [SerializeField] private TMP_Text timerText;

    [Header("Notification UI")]
    [SerializeField] private GameObject notificationExitUnlocked;

    public void UpdateScore(int score)
    {
        if (scoreText == null)
            return;

        scoreText.text = score.ToString("000");
    }

    public void UpdateErrors(int errors)
    {
        if (errorIndicators == null)
            return;

        for (int i = 0; i < errorIndicators.Length; i++)
        {
            if (errorIndicators[i] == null)
                continue;

            errorIndicators[i].sprite =
                i < errors ? crossSprite : emptySprite;
        }
    }

    public void UpdateBattery(float battery)
    {
        battery = Mathf.Clamp(battery, 0f, 100f);

        if (batteryBarFill != null)
            batteryBarFill.fillAmount = battery / 100f;

        if (batteryPercentage != null)
            batteryPercentage.text =
                Mathf.CeilToInt(battery) + "%";
    }

    public void UpdateTimer(float remainingTime)
    {
        remainingTime = Mathf.Max(remainingTime, 0f);

        int totalSeconds = Mathf.CeilToInt(remainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        if (timerText != null)
        {
            timerText.text =
                minutes.ToString("00") + ":" +
                seconds.ToString("00");
        }
    }

    public void ShowExitUnlockedNotification()
    {
        if (notificationExitUnlocked == null)
            return;

        notificationExitUnlocked.SetActive(true);
        CancelInvoke(nameof(HideExitUnlockedNotification));
        Invoke(nameof(HideExitUnlockedNotification), 3f);
    }

    private void HideExitUnlockedNotification()
    {
        if (notificationExitUnlocked != null)
            notificationExitUnlocked.SetActive(false);
    }

}
