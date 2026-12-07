using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pengelola progres quest "5 barang kenangan" + penghitung di pojok layar.
/// Pasang pada GameObject kosong "QuestManager" di SceneRuangTamu.
/// </summary>
public class MemoryQuestManager : MonoBehaviour
{
    public static MemoryQuestManager Instance { get; private set; }

    [Header("Referensi UI Counter (Legacy Text)")]
    [SerializeField] private GameObject questCounterPanel;
    [SerializeField] private Text questCounterText;

    [Header("Pengaturan Quest")]
    [SerializeField] private int totalKenangan = 5;
    [SerializeField] private string formatTeksCounter = "Kenangan: {0} / {1}";
    [SerializeField] private string formatTeksSelesai = "Kenangan: {0} / {1} (Lengkap!)";
    [SerializeField] private Color warnaNormal = Color.white;
    [SerializeField] private Color warnaLengkap = new Color(1f, 0.85f, 0.35f, 1f);

    [Header("Animasi UI")]
    [SerializeField] private float durasiFadeMuncul = 0.35f;
    [SerializeField] private float skalaDenyut = 1.12f;
    [SerializeField] private float durasiDenyut = 0.12f;

    // Event untuk sistem lain (mis. hadiah akhir) agar tidak perlu mengecek tiap frame.
    public event System.Action<int, int> OnProgressBerubah;
    public event System.Action OnSemuaTerkumpul;

    // static: progres tetap aman saat pemain bolak-balik ke SceneKamar.
    private static readonly HashSet<string> idTerkumpul = new HashSet<string>();
    private static bool questSudahAktif = false;

    public int JumlahTerkumpul => Mathf.Min(idTerkumpul.Count, totalKenangan);
    public int TotalKenangan => totalKenangan;
    public bool SudahSemuaTerkumpul => idTerkumpul.Count >= totalKenangan;
    public bool QuestSudahAktif => questSudahAktif;

    private CanvasGroup panelCanvasGroup;
    private bool counterTerlihat;
    private Coroutine coroutineFade;
    private Coroutine coroutineDenyut;

    // Mengosongkan data static setiap kali Play ditekan (penting jika Domain Reload dimatikan).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetProgresQuest()
    {
        idTerkumpul.Clear();
        questSudahAktif = false;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (questCounterPanel != null)
        {
            // Panel selalu aktif; yang diatur hanya transparansinya.
            // Dengan begitu urutan Start() antar script tidak jadi masalah.
            questCounterPanel.SetActive(true);

            panelCanvasGroup = questCounterPanel.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = questCounterPanel.AddComponent<CanvasGroup>();
            }

            panelCanvasGroup.interactable = false;
            panelCanvasGroup.blocksRaycasts = false;
            panelCanvasGroup.alpha = questSudahAktif ? 1f : 0f;
        }

        counterTerlihat = questSudahAktif;
        PerbaruiTeksUI();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>
    /// Memunculkan counter dengan fade-in. Dipanggil setelah dialog awal selesai.
    /// Aman dipanggil berkali-kali.
    /// </summary>
    public void TampilkanCounter()
    {
        questSudahAktif = true;
        PerbaruiTeksUI();

        if (counterTerlihat || panelCanvasGroup == null)
        {
            counterTerlihat = true;
            return;
        }

        counterTerlihat = true;
        if (coroutineFade != null) StopCoroutine(coroutineFade);
        coroutineFade = StartCoroutine(FadeInRoutine());
    }

    /// <summary>Apakah barang kenangan dengan ID ini sudah pernah diambil.</summary>
    public bool SudahDiambil(string memoryId)
    {
        if (string.IsNullOrWhiteSpace(memoryId)) return false;
        return idTerkumpul.Contains(memoryId.Trim().ToLower());
    }

    /// <summary>
    /// Menambah progres +1 jika ID belum pernah dikumpulkan.
    /// Mengembalikan true bila ini kenangan baru.
    /// </summary>
    public bool KumpulkanKenangan(string memoryId)
    {
        if (string.IsNullOrWhiteSpace(memoryId))
        {
            Debug.LogWarning("Memory ID kosong! Isi ID unik pada objek kenangan.");
            return false;
        }

        string idBersih = memoryId.Trim().ToLower();
        if (!idTerkumpul.Add(idBersih)) return false;

        if (!questSudahAktif) TampilkanCounter();

        PerbaruiTeksUI();

        if (counterTerlihat && questCounterPanel != null)
        {
            if (coroutineDenyut != null) StopCoroutine(coroutineDenyut);
            coroutineDenyut = StartCoroutine(DenyutRoutine());
        }

        Debug.Log($"Kenangan ditemukan ({idBersih}): {JumlahTerkumpul}/{totalKenangan}");

        OnProgressBerubah?.Invoke(JumlahTerkumpul, totalKenangan);
        if (idTerkumpul.Count == totalKenangan) OnSemuaTerkumpul?.Invoke();

        return true;
    }

    private void PerbaruiTeksUI()
    {
        if (questCounterText == null) return;

        if (SudahSemuaTerkumpul)
        {
            questCounterText.text = string.Format(formatTeksSelesai, JumlahTerkumpul, totalKenangan);
            questCounterText.color = warnaLengkap;
        }
        else
        {
            questCounterText.text = string.Format(formatTeksCounter, JumlahTerkumpul, totalKenangan);
            questCounterText.color = warnaNormal;
        }
    }

    private IEnumerator FadeInRoutine()
    {
        float alphaAwal = panelCanvasGroup.alpha;
        float waktu = 0f;

        while (waktu < durasiFadeMuncul)
        {
            waktu += Time.deltaTime;
            panelCanvasGroup.alpha = Mathf.Lerp(alphaAwal, 1f, Mathf.Clamp01(waktu / durasiFadeMuncul));
            yield return null;
        }

        panelCanvasGroup.alpha = 1f;
    }

    private IEnumerator DenyutRoutine()
    {
        Transform target = questCounterPanel.transform;
        Vector3 skalaNormal = Vector3.one;
        Vector3 skalaBesar = new Vector3(skalaDenyut, skalaDenyut, 1f);

        target.localScale = skalaNormal;

        float waktu = 0f;
        while (waktu < durasiDenyut)
        {
            waktu += Time.deltaTime;
            target.localScale = Vector3.Lerp(skalaNormal, skalaBesar, waktu / durasiDenyut);
            yield return null;
        }

        waktu = 0f;
        while (waktu < durasiDenyut)
        {
            waktu += Time.deltaTime;
            target.localScale = Vector3.Lerp(skalaBesar, skalaNormal, waktu / durasiDenyut);
            yield return null;
        }

        target.localScale = skalaNormal;
    }
}