using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro; // Hapus baris ini jika tidak memakai TextMeshPro untuk teks persentase

public class SettingsController : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("UI Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Teks Persentase (Opsional)")]
    public TMP_Text musicPercentText;
    public TMP_Text sfxPercentText;

    private const string BGM_PARAM = "BGMVolume";
    private const string SFX_PARAM = "SFXVolume";

    private void Start()
    {
        // Ambil nilai tersimpan (default 0.8 = 80%, 0.7 = 70%)
        float savedMusic = PlayerPrefs.GetFloat(BGM_PARAM, 0.8f);
        float savedSFX = PlayerPrefs.GetFloat(SFX_PARAM, 0.7f);

        // Pasang nilai awal ke Slider
        if (musicSlider != null)
        {
            musicSlider.value = savedMusic;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSFX;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        // Terapkan volume saat game mulai
        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);
    }

    public void SetMusicVolume(float value)
    {
        // Konversi nilai slider (0.0001 - 1) ke Desibel (-80 dB - 0 dB)
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        audioMixer.SetFloat(BGM_PARAM, dB);
        PlayerPrefs.SetFloat(BGM_PARAM, value);

        if (musicPercentText != null)
            musicPercentText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    public void SetSFXVolume(float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        audioMixer.SetFloat(SFX_PARAM, dB);
        PlayerPrefs.SetFloat(SFX_PARAM, value);

        if (sfxPercentText != null)
            sfxPercentText.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}