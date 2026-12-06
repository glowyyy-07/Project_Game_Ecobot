
using UnityEngine;
using UnityEngine.InputSystem; 
using UnityEngine.SceneManagement; 

public class PauseUIController : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private EcoBotGameManager gameManager;

    [Header("Referensi Panel")]
    [SerializeField] private GameObject panelPause;
    [SerializeField] private GameObject panelKonfirmasiMenu;

    [Header("Nama Scene Tujuan")]
    [SerializeField] private string namaSceneMenu = "MainMenu";

    private bool isPaused;



    private void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (panelPause != null)
            panelPause.SetActive(false);

        if (panelKonfirmasiMenu != null)
            panelKonfirmasiMenu.SetActive(false);
    }

    private void Update()
    {

    if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        Debug.Log("Esc ditekan");

        if (gameManager != null &&
            (gameManager.IsGameOver || gameManager.HasWon))
            return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                TombolLanjutkan();
            else
                TombolPause();
        }
    }

    public void TombolPause()
{
    Debug.Log("TOMBOL PAUSE BERHASIL DITEKAN!");

    if (isPaused)
    {
        Debug.LogWarning("Game sudah dalam kondisi Pause.");
        return;
    }

    if (gameManager == null)
    {
        Debug.LogError("GameManager belum terhubung!");
        return;
    }

    if (gameManager.IsGameOver || gameManager.HasWon)
    {
        Debug.LogWarning("Game sudah berakhir!");
        return;
    }

    isPaused = true;
    Time.timeScale = 0f;

    if (panelPause != null)
    {
        panelPause.SetActive(true);
        Debug.Log("Pause Panel berhasil diaktifkan!");
    }
    else
    {
        Debug.LogError("Referensi Panel Pause kosong!");
    }

    if (panelKonfirmasiMenu != null)
        panelKonfirmasiMenu.SetActive(false);

    Debug.Log("Game berhasil di-Pause!");
}

    public void TombolLanjutkan()
    {
        if (!isPaused)
            return;

        if (panelKonfirmasiMenu != null)
            panelKonfirmasiMenu.SetActive(false);

        if (panelPause != null)
            panelPause.SetActive(false);

        isPaused = false;
        Time.timeScale = 1f;
    }

    public void TombolBukaKonfirmasiMenu()
    {
        if (!isPaused)
            return;

        if (panelPause != null)
            panelPause.SetActive(false);

        if (panelKonfirmasiMenu != null)
            panelKonfirmasiMenu.SetActive(true);
    }

    public void TombolBatalKonfirmasi()
    {
        if (!isPaused)
            return;

        if (panelKonfirmasiMenu != null)
            panelKonfirmasiMenu.SetActive(false);

        if (panelPause != null)
            panelPause.SetActive(true);

        Time.timeScale = 0f;
    }

    public void TombolKonfirmasiKeMenu()
    {
        if (!isPaused)
            return;

        Time.timeScale = 1f;
        isPaused = false;

        SceneManager.LoadScene(namaSceneMenu);
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
    }
}
