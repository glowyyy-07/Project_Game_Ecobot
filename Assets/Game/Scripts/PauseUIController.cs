using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseUIController : MonoBehaviour
{
    [Header("Referensi Panel")]
    public GameObject panelPause;
    public GameObject panelKonfirmasiMenu;

    [Header("Nama Scene Tujuan")]
    public string namaSceneGameplay = "AntarmukaGame";
    public string namaSceneMenu = "MainMenu";

    void Start()
    {
        // Pastikan saat awal dibuka, panel pause aktif dan pop-up konfirmasi tersembunyi
        if (panelPause != null) panelPause.SetActive(true);
        if (panelKonfirmasiMenu != null) panelKonfirmasiMenu.SetActive(false);
    }

    public void TombolLanjutkan()
    {
        Time.timeScale = 1f;
        // Jika PauseScreen dipanggil secara Additive di atas gameplay, unload scene ini;
        // jika dipanggil tunggal, kembali ke scene gameplay.
        if (SceneManager.sceneCount > 1)
            SceneManager.UnloadSceneAsync("PauseScreen");
        else
            SceneManager.LoadScene(namaSceneGameplay);
    }

    public void TombolBukaKonfirmasiMenu()
    {
        if (panelKonfirmasiMenu != null)
            panelKonfirmasiMenu.SetActive(true);
    }

    public void TombolBatalKonfirmasi()
    {
        if (panelKonfirmasiMenu != null)
            panelKonfirmasiMenu.SetActive(false);
    }

    public void TombolKonfirmasiKeMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(namaSceneMenu);
    }
}