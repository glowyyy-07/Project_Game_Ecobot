using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EcoBotGameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private int targetScore = 500;
    [SerializeField] private int maxErrors = 3;
    [SerializeField] private float startingTime = 180f;

    [Header("Battery Consumption")]
    [SerializeField] private float batteryDrainPerSecond = 0.2f;

    [Header("Scene Settings")]
    [SerializeField] private string winSceneName = "WinsScreen";
    [SerializeField] private string gameOverSceneName = "GameOverScreen";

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

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip levelCompleteClip;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip countdownClip;
    [SerializeField] private int countdownStartSecond = 3;

    [Header("Testing")]
    [SerializeField] private bool enableTesting = true;

    private bool hasShownExitNotification;
    private bool isGameOver;
    private bool hasWon;
    private bool isChangingScene;
    private bool hasPlayedCountdown;

    private float remainingTime;
    private float elapsedTime;
    private int lastDisplayedSecond = -1;
    private int finalRating;

    private int organicCount;
    private int nonOrganicCount;
    private int b3Count;

    public int Score => score;
    public int TargetScore => targetScore;
    public float Battery => battery;
    public int Errors => errors;
    public float RemainingTime => remainingTime;
    public bool IsGameOver => isGameOver;
    public bool HasWon => hasWon;
    public float ElapsedTime => elapsedTime;
    public int FinalRating => finalRating;

    private void Awake()
    {
        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        remainingTime = startingTime;

        if (exitDoor != null)
            exitDoor.SetUnlocked(score >= targetScore);

        UpdateAllUI();
    }

    private void Update()
    {
        UpdateTesting();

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
            GameOver("WAKTU HABIS!");
            return;
        }

        remainingTime -= Time.deltaTime;

        if (remainingTime < 0f)
            remainingTime = 0f;

        int currentSecond = Mathf.CeilToInt(remainingTime);

        if (currentSecond != lastDisplayedSecond)
        {
            UpdateTimerUI();

            if (!hasPlayedCountdown && currentSecond <= countdownStartSecond && currentSecond > 0)
            {
                hasPlayedCountdown = true;

                if (sfxSource != null && countdownClip != null)
                    sfxSource.PlayOneShot(countdownClip);
            }
        }

        if (remainingTime <= 0f)
            GameOver("WAKTU HABIS!");
    }

    private void UpdateBatteryConsumption()
    {
        if (isGameOver || hasWon)
            return;

        if (batteryDrainPerSecond <= 0f)
            return;

        ReduceBattery(batteryDrainPerSecond * Time.deltaTime);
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
                organicCount++;
                break;

            case TrashCategory.NonOrganic:
                scoreReward = 20;
                batteryReward = 2f;
                nonOrganicCount++;
                break;

            case TrashCategory.B3:
                scoreReward = 50;
                batteryReward = 5f;
                b3Count++;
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
            GameOver("TERLALU BANYAK KESALAHAN!");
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

            GameOver("BATERAI HABIS!");
        }
    }

    public void AddBattery(float amount)
    {
        if (isGameOver || hasWon || amount <= 0f)
            return;

        battery = Mathf.Clamp(battery + amount, 0f, 100f);

        if (gameUIManager != null)
            gameUIManager.UpdateBattery(battery);
    }

    public void AddScore(int amount)
    {
        if (isGameOver || hasWon || amount <= 0)
            return;

        score += amount;

        if (gameUIManager != null)
            gameUIManager.UpdateScore(score);

        CheckWinCondition();
    }

    public void AddTime(float amount)
    {
        if (isGameOver || hasWon || amount <= 0f)
            return;

        remainingTime += amount;

        if (remainingTime > countdownStartSecond)
            hasPlayedCountdown = false;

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

            if (!hasShownExitNotification)
            {
                hasShownExitNotification = true;

                if (gameUIManager != null)
                    gameUIManager.ShowExitUnlockedNotification();
            }
        }
    }

    private void SaveGameResult()
    {
        PlayerPrefs.SetInt("SkorTerakhir", score);

        int totalSeconds = Mathf.FloorToInt(elapsedTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        string formattedTime =
            minutes.ToString("00") + ":" +
            seconds.ToString("00");

        PlayerPrefs.SetString("WaktuTerpakai", formattedTime);

        PlayerPrefs.SetInt("SampahOrganik", organicCount);
        PlayerPrefs.SetInt("SampahAnorganik", nonOrganicCount);
        PlayerPrefs.SetInt("SampahB3", b3Count);

        PlayerPrefs.Save();
    }

    public void GameOver()
    {
        GameOver("PERMAINAN BERAKHIR!");
    }

    private void GameOver(string reason)
    {
        if (isGameOver || hasWon || isChangingScene)
            return;

        isGameOver = true;
        isChangingScene = true;

        if (sfxSource != null && gameOverClip != null)
            sfxSource.PlayOneShot(gameOverClip);

        PlayerPrefs.SetString("AlasanKalah", reason);
        PlayerPrefs.SetInt("SkorTerakhir", score);

        SaveGameResult();

        if (playerController != null)
            playerController.enabled = false;

        if (playerAnimator != null)
            playerAnimator.SetTrigger("Defeat");

        Debug.Log("GAME OVER! Penyebab: " + reason);

        StartCoroutine(LoadResultScene(gameOverSceneName, 1f));
    }

    public void WinGame()
    {
        if (isGameOver || hasWon || isChangingScene)
            return;

        if (score < targetScore)
            return;

        CalculateFinalRating();

        hasWon = true;
        isChangingScene = true;

        if (sfxSource != null && levelCompleteClip != null)
            sfxSource.PlayOneShot(levelCompleteClip);

        SaveGameResult();

        PlayerPrefs.SetInt("JumlahBintang", finalRating);
        PlayerPrefs.Save();

        if (playerController != null)
            playerController.enabled = false;

        if (playerAnimator != null)
            playerAnimator.SetTrigger("Victory");

        Debug.Log(
            "VICTORY! Skor: " + score +
            " | Waktu terpakai: " + elapsedTime.ToString("F1") +
            " detik | Rating: " + finalRating + " bintang."
        );

        StartCoroutine(LoadResultScene(winSceneName, 1f));
    }

    private IEnumerator LoadResultScene(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private void UpdateTesting()
    {
        if (!enableTesting)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            score = targetScore;
            UpdateAllUI();
            CheckWinCondition();

            Debug.Log("TEST: Skor target tercapai.");
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            WinGame();

            Debug.Log("TEST: Memicu kondisi menang.");
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            GameOver("TEST GAME OVER!");

            Debug.Log("TEST: Memicu kondisi kalah.");
        }
    }
}
