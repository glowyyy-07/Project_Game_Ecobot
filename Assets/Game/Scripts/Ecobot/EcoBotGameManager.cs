
using UnityEngine;

public class EcoBotGameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private int targetScore = 500;
    [SerializeField] private int maxErrors = 3;
    [SerializeField] private float startingTime = 120f;

    [Header("Player Status")]
    [SerializeField] private int score = 0;
    [SerializeField] private float battery = 100f;
    [SerializeField] private int errors = 0;

    [Header("UI References")]
    [SerializeField] private GameUIManager gameUIManager;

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

    private void Start()
    {
        remainingTime = startingTime;

        UpdateAllUI();
    }

    private void Update()
    {
        if (isGameOver || hasWon)
            return;

        UpdateGameTimer();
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

        battery = Mathf.Clamp(battery - amount, 0f, 100f);

        if (gameUIManager != null)
            gameUIManager.UpdateBattery(battery);

        Debug.Log("Baterai: " + battery + "%");

        if (battery <= 0f)
            GameOver();
    }

    public void AddBattery(float amount)
    {
        if (isGameOver || hasWon)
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
            Debug.Log("Target skor tercapai! Pintu keluar terbuka.");
            WinGame();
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

        hasWon = true;

        // Hentikan pergerakan EcoBot.
        if (playerController != null)
            playerController.enabled = false;

        // Jalankan animasi Victory.
        if (playerAnimator != null)
            playerAnimator.SetTrigger("Victory");

        Debug.Log("VICTORY! Eco-Bot berhasil menyelesaikan misi.");
    }
}
