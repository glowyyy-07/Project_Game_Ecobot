using UnityEngine;
using UnityEngine.SceneManagement;

public class InstructionsUIController : MonoBehaviour
{
    [Header("Opsional: Isi jika dipakai sebagai Panel Pop-up di MainMenu")]
    public GameObject panelInstructions;

    [Header("Nama Scene Tujuan")]
    public string namaSceneMenu = "MainMenu";
    public string namaSceneGameplay = "AntarmukaGame";

    public void TombolKembali()
    {
        if (panelInstructions != null)
        {
            panelInstructions.SetActive(false);
        }
        else if (SceneManager.sceneCount > 1)
        {
            SceneManager.UnloadSceneAsync("InstructionsScreen");
        }
        else
        {
            SceneManager.LoadScene(namaSceneMenu);
        }
    }

    public void TombolMulaiMain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(namaSceneGameplay);
    }
}