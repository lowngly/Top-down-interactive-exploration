using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance;

    [Header("Referensi UI")]
    public Image layarHitam;
    public float durasiFade = 0.6f;

    private string targetSpawnName = "";
    private bool sedangTransisi = false;

    void Awake()
    {
        // Menjaga objek biar FadeCanvas tetep hidup pas pindah scene
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += SaatSceneDimuat;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= SaatSceneDimuat;
    }

    // Otomatis memudarkan layar hitam kembali jadi terang pas scene baru kebuka
    private void SaatSceneDimuat(Scene scene, LoadSceneMode mode)
    {
        // Jika pindah lewat pintu, pindahkan posisi Player ke titik spawn tujuan
        if (!string.IsNullOrEmpty(targetSpawnName))
        {
            GameObject titikSpawn = GameObject.Find(targetSpawnName);
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (titikSpawn != null && player != null)
            {
                player.transform.position = titikSpawn.transform.position;
            }

            targetSpawnName = "";
        }

        sedangTransisi = false;
        StartCoroutine(ProsesFade(1f, 0f));
    }

    // 1. Dipakai oleh tombol MainMenu (tanpa titik spawn)
    public void PindahScene(string namaScene)
    {
        PindahScene(namaScene, "");
    }

    // 2. Dipakai oleh Pintu Ruangan (membawa nama titik spawn tujuan)
    public void PindahScene(string namaScene, string namaTitikSpawn)
    {
        if (sedangTransisi) return;
        targetSpawnName = namaTitikSpawn;
        StartCoroutine(TransisiKeScene(namaScene));
    }

    private IEnumerator TransisiKeScene(string namaScene)
    {
        sedangTransisi = true;

        // 1. Layar meredup menjadi hitam (Fade Out)
        yield return StartCoroutine(ProsesFade(0f, 1f));

        // 2. Pindah ke scene tujuan
        SceneManager.LoadScene(namaScene);
    }

    private IEnumerator ProsesFade(float alphaAwal, float alphaAkhir)
    {
        if (layarHitam == null) yield break;

        // Blokir klik selama layar sedang gelap
        layarHitam.raycastTarget = true;

        float waktu = 0f;
        Color warna = layarHitam.color;

        while (waktu < durasiFade)
        {
            waktu += Time.unscaledDeltaTime;
            warna.a = Mathf.Lerp(alphaAwal, alphaAkhir, waktu / durasiFade);
            layarHitam.color = warna;
            yield return null;
        }

        warna.a = alphaAkhir;
        layarHitam.color = warna;

        // Buka kembali akses klik kalo layar sudah transparan penuh
        layarHitam.raycastTarget = (alphaAkhir > 0.01f);
    }
}