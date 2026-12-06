using UnityEngine;

public class FloatingAnimation : MonoBehaviour
{
    [Header("Melayang (naik-turun)")]
    [SerializeField] private bool aktifMelayang = true;
    [SerializeField] private float tinggiMelayang = 0.1f;
    [SerializeField] private float kecepatanMelayang = 2f;

    [Header("Goyang (rotasi)")]
    [SerializeField] private bool aktifGoyang = true;
    [SerializeField] private float sudutGoyang = 6f;
    [SerializeField] private float kecepatanGoyang = 2.5f;

    [Header("Berdenyut (skala)")]
    [SerializeField] private bool aktifDenyut = false;
    [SerializeField] private float besarDenyut = 0.06f;
    [SerializeField] private float kecepatanDenyut = 3f;

    [Header("Pengaturan")]
    [SerializeField] private bool acakFase = true;
    [SerializeField] private bool abaikanTimeScale = false;

    private Vector3 posisiAwal;
    private Vector3 skalaAwal;
    private Quaternion rotasiAwal;
    private float fase;

    private void OnEnable()
    {
        if (GetComponent<Rigidbody2D>() != null)
        {
            Debug.LogWarning(
                "FloatingAnimation dipasang di objek ber-Rigidbody2D (" + name +
                "). Pindahkan ke anak sprite agar tidak bentrok dengan fisika/Magnet.",
                this
            );
        }

        posisiAwal = transform.localPosition;
        skalaAwal = transform.localScale;
        rotasiAwal = transform.localRotation;

        // Supaya banyak objek tidak bergerak serempak.
        fase = acakFase ? Random.Range(0f, Mathf.PI * 2f) : 0f;
    }

    private void Update()
    {
        float waktu = abaikanTimeScale ? Time.unscaledTime : Time.time;

        if (aktifMelayang)
        {
            float offsetY = Mathf.Sin(waktu * kecepatanMelayang + fase) * tinggiMelayang;
            transform.localPosition = posisiAwal + new Vector3(0f, offsetY, 0f);
        }

        if (aktifGoyang)
        {
            float sudut = Mathf.Sin(waktu * kecepatanGoyang + fase) * sudutGoyang;
            transform.localRotation = rotasiAwal * Quaternion.Euler(0f, 0f, sudut);
        }

        if (aktifDenyut)
        {
            float skala = 1f + Mathf.Sin(waktu * kecepatanDenyut + fase) * besarDenyut;
            transform.localScale = skalaAwal * skala;
        }
    }

    private void OnDisable()
    {
        // Kembalikan ke kondisi awal.
        transform.localPosition = posisiAwal;
        transform.localRotation = rotasiAwal;
        transform.localScale = skalaAwal;
    }
}