
using System.Collections;
using UnityEngine;

public class MapTransition : MonoBehaviour
{
    [Header("Tujuan Player")]
    [SerializeField] private Transform titikTujuanPlayer;

    [Header("Batas Kamera Map Tujuan")]
    [SerializeField] private BoxCollider2D batasKameraTujuan;

    [Header("Referensi Kamera")]
    [SerializeField] private CameraFollow cameraFollow;

    [Header("Animasi Layar Gelap")]
    [SerializeField] private CanvasGroup layarHitam;
    [SerializeField] private float durasiFade = 0.4f;

    private bool sedangTransisi = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || sedangTransisi)
            return;

        if (titikTujuanPlayer == null ||
            batasKameraTujuan == null ||
            cameraFollow == null ||
            layarHitam == null)
        {
            Debug.LogError(
                "Referensi MapTransition belum lengkap!"
            );
            return;
        }

        StartCoroutine(
            ProsesPindahMap(other.transform)
        );
    }

    private IEnumerator ProsesPindahMap(Transform player)
    {
        sedangTransisi = true;

        // 1. Layar menjadi hitam
        yield return StartCoroutine(Fade(0f, 1f));

        // 2. Pindahkan Eco-Bot
        player.position = titikTujuanPlayer.position;

        // 3. Ganti batas kamera ke map tujuan
        cameraFollow.SetCameraBounds(batasKameraTujuan);

        // 4. Tunggu sebentar sebelum layar kembali terang
        yield return new WaitForSeconds(0.15f);

        // 5. Layar kembali terang
        yield return StartCoroutine(Fade(1f, 0f));

        sedangTransisi = false;
    }

    private IEnumerator Fade(float nilaiAwal, float nilaiAkhir)
    {
        float waktu = 0f;

        while (waktu < durasiFade)
        {
            waktu += Time.deltaTime;

            layarHitam.alpha = Mathf.Lerp(
                nilaiAwal,
                nilaiAkhir,
                waktu / durasiFade
            );

            yield return null;
        }

        layarHitam.alpha = nilaiAkhir;
    }
}
