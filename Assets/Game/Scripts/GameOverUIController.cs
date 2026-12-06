
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUIController : MonoBehaviour
{
    [Header("Referensi Teks UI")]
    public TMP_Text textPenyebabKalah;
    public TMP_Text textSkorAkhir;

    [Header("Nama Scene Tujuan")]
    public string namaSceneGameplay = "AntarmukaGame";
    public string namaSceneMenu = "MainMenu";

    private void Start()
    {
        string penyebab =
            PlayerPrefs.GetString("AlasanKalah", "PERMAINAN BERAKHIR!");

        int skor = PlayerPrefs.GetInt("SkorTerakhir", 0);

        TampilkanDataGameOver(penyebab, skor);
    }

    public void TampilkanDataGameOver(string alasan, int skor)
    {
        if (textPenyebabKalah != null)
            textPenyebabKalah.text = alasan;

        if (textSkorAkhir != null)
            textSkorAkhir.text = "SKOR AKHIR: " + skor;
    }

    public void TombolRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(namaSceneGameplay);
    }

    public void TombolMenuUtama()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(namaSceneMenu);
    }
}
