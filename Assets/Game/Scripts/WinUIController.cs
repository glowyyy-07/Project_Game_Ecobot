
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class WinUIController : MonoBehaviour
{
    [Header("Referensi Teks UI")]
    public TMP_Text textSkorAkhir;
    public TMP_Text textWaktuTerpakai;
    public TMP_Text textKomposisiSampah;

    [Header("Rating 3 Bintang")]
    public TMP_Text[] bintangTeks;
    public Color warnaBintangAktif = new Color32(245, 183, 0, 255);
    public Color warnaBintangMati = new Color32(74, 82, 93, 255);

    [Header("Nama Scene Tujuan")]
    public string namaSceneGameplay = "AntarmukaGame";
    public string namaSceneMenu = "MainMenu";

    private void Start()
    {
        int skor = PlayerPrefs.GetInt("SkorTerakhir", 0);
        string waktu = PlayerPrefs.GetString("WaktuTerpakai", "00:00");

        int organik = PlayerPrefs.GetInt("SampahOrganik", 0);
        int anorganik = PlayerPrefs.GetInt("SampahAnorganik", 0);
        int b3 = PlayerPrefs.GetInt("SampahB3", 0);

        int jumlahBintang = PlayerPrefs.GetInt("JumlahBintang", 1);

        TampilkanDataWin(
            skor, waktu, organik, anorganik, b3, jumlahBintang
        );
    }

    public void TampilkanDataWin(
        int skor, string waktu,
        int organik, int anorganik, int b3,
        int bintang)
    {
        if (textSkorAkhir != null)
            textSkorAkhir.text = "SKOR AKHIR: " + skor;

        if (textWaktuTerpakai != null)
            textWaktuTerpakai.text = "WAKTU: " + waktu;

        if (textKomposisiSampah != null)
        {
            textKomposisiSampah.text =
                $"ORGANIK: {organik}  |  ANORGANIK: {anorganik}  |  B3: {b3}";
        }

        if (bintangTeks == null)
            return;

        for (int i = 0; i < bintangTeks.Length; i++)
        {
            if (bintangTeks[i] != null)
            {
                bintangTeks[i].color =
                    (i < bintang) ? warnaBintangAktif : warnaBintangMati;
            }
        }
    }

    public void TombolMainLagi()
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
