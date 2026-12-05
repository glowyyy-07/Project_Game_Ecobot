
using UnityEngine;

public class EcoBotGameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private int targetScore = 500;
    [SerializeField] private int maxErrors = 3;
    [SerializeField] private float startingTime = 180f;

    [Header("Battery Consumption")]
    [SerializeField] private float batteryDrainPerSecond = 0.2f;

    [Header("Player Status")]
    [SerializeField] private int score = 0;
    [SerializeField] private float battery = 100f;
    [SerializeField] private int errors = 0;

    [Header("UI References")]
    [SerializeField] private GameUIManager gameUIManager;

    [Header("Exit Door Reference")]
    [SerializeField] private ExitDoor exitDoor;

    [Header("Player References")]
    [SerializeField] private EcoBotController playerController;
    [SerializeField] private Animator playerAnimator;

    private float remainingTime;
    private int lastDisplayedSecond = -1;

    private bool isGameOver;
    private bool hasWon;

    public int Score => score;
    public int TargetScore => targetScore;
    public float Battery => battery;
    public int Errors => errors;
    public float RemainingTime => remainingTime;
    public bool IsGameOver => isGameOver;
    public bool HasWon => hasWon;

   private float elapsedTime;
    private int finalRating;

    public float ElapsedTime => elapsedTime;
    public int FinalRating => finalRating; 

    private void Start()
    {
        remainingTime = startingTime;

        if (exitDoor != null)
            exitDoor.SetUnlocked(score >= targetScore);

        UpdateAllUI();
    }

    private void Update()
    {
        if (isGameOver || hasWon)
            return;

        elapsedTime += Time.deltaTime;

        UpdateGameTimer();
        UpdateBatteryConsumption();
    }

    private void CalculateFinalRating()
    {
        if (score >= 600 && elapsedTime <= 100f)
        {
            finalRating = 3;
        }
        else if (score >= 500 && elapsedTime <= 115f)
        {
            finalRating = 2;
        }
        else if (score >= 500)
        {
            finalRating = 1;
        }
        else
        {
            finalRating = 0;
        }
    }

    private void UpdateGameTimer()
    {
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            GameOver();
            return;
        }

        remainingTime -= Time.deltaTime;

        if (remainingTime < 0f)
            remainingTime = 0f;

        int currentSecond = Mathf.CeilToInt(remainingTime);

        if (currentSecond != lastDisplayedSecond)
            UpdateTimerUI();

        if (remainingTime <= 0f)
            GameOver();
    }

    private void UpdateBatteryConsumption()
    {
        if (isGameOver || hasWon)
            return;

        if (batteryDrainPerSecond <= 0f)
            return;

        ReduceBattery(
            batteryDrainPerSecond * Time.deltaTime
        );
    }

    private void UpdateAllUI()
    {
        if (gameUIManager == null)
        {
            Debug.LogWarning("GameUIManager belum dihubungkan!");
            return;
        }

        gameUIManager.UpdateScore(score);
        gameUIManager.UpdateErrors(errors);
        gameUIManager.UpdateBattery(battery);
        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (gameUIManager == null)
            return;

        gameUIManager.UpdateTimer(remainingTime);
        lastDisplayedSecond = Mathf.CeilToInt(remainingTime);
    }

    public void RegisterCorrectDeposit(TrashCategory category)
    {
        if (isGameOver || hasWon)
            return;

        int scoreReward = 0;
        float batteryReward = 0f;

        switch (category)
        {
            case TrashCategory.Organic:
                scoreReward = 10;
                batteryReward = 1f;
                break;

            case TrashCategory.NonOrganic:
                scoreReward = 20;
                batteryReward = 2f;
                break;

            case TrashCategory.B3:
                scoreReward = 50;
                batteryReward = 5f;
                break;
        }

        score += scoreReward;
        battery = Mathf.Clamp(battery + batteryReward, 0f, 100f);

        UpdateAllUI();

        CheckWinCondition();

        Debug.Log(
            "Berhasil memilah " + category +
            " | Skor: " + score +
            " | Baterai: " + battery + "%"
        );
    }

    public void RegisterWrongDeposit()
    {
        if (isGameOver || hasWon)
            return;

        errors++;

        if (gameUIManager != null)
            gameUIManager.UpdateErrors(errors);

        Debug.Log("Kesalahan: " + errors + "/" + maxErrors);

        if (errors >= maxErrors)
            GameOver();
    }

    public void ReduceBattery(float amount)
    {
        if (isGameOver || hasWon)
            return;

        if (amount <= 0f)
            return;

        battery = Mathf.Clamp(battery - amount, 0f, 100f);

        if (gameUIManager != null)
            gameUIManager.UpdateBattery(battery);

        if (battery <= 0f)
        {
            battery = 0f;

            if (gameUIManager != null)
                gameUIManager.UpdateBattery(battery);

            GameOver();
            return;
        }
    }

    public void AddBattery(float amount)
    {
        if (isGameOver || hasWon)
            return;

        if (amount <= 0f)
            return;

        battery = Mathf.Clamp(battery + amount, 0f, 100f);

        if (gameUIManager != null)
            gameUIManager.UpdateBattery(battery);
    }

    public void AddScore(int amount)
    {
        if (isGameOver || hasWon)
            return;

        score += amount;

        if (gameUIManager != null)
            gameUIManager.UpdateScore(score);

        CheckWinCondition();
    }


    public void AddTime(float amount)
    {
        if (isGameOver || hasWon)
            return;

        if (amount <= 0f)
            return;

        remainingTime += amount;

        UpdateTimerUI();

        Debug.Log(
            "Power-Up Add Time aktif! Waktu bertambah " +
            amount + " detik. Sisa waktu: " +
            remainingTime.ToString("F1") + " detik."
        );
    }


    public void CheckWinCondition()
    {
        if (isGameOver || hasWon)
            return;

        if (score >= targetScore)
        {
            if (exitDoor != null)
                exitDoor.SetUnlocked(true);
        }
    }

    public void GameOver()
    {
        if (isGameOver || hasWon)
            return;

        isGameOver = true;

        // Hentikan pergerakan EcoBot.
        if (playerController != null)
            playerController.enabled = false;

        // Jalankan animasi Defeat.
        if (playerAnimator != null)
            playerAnimator.SetTrigger("Defeat");

        Debug.Log("GAME OVER!");
    }

    public void WinGame()
    {
        if (isGameOver || hasWon)
            return;

        if (score < targetScore)
            return;

        CalculateFinalRating();

        hasWon = true;

        if (playerController != null)
            playerController.enabled = false;

        if (playerAnimator != null)
            playerAnimator.SetTrigger("Victory");

        Debug.Log(
            "VICTORY! Skor: " + score +
            " | Waktu terpakai: " + elapsedTime.ToString("F1") +
            " detik | Rating: " + finalRating + " bintang."
        );
    }

}
