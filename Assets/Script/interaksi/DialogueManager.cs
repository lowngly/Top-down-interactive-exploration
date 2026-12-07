using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

[System.Serializable]
public struct DialogueLine
{
    public string speakerName;
    [TextArea(2, 4)]
    public string sentence;
    public Sprite portraitLeft;
    public Sprite portraitRight;
    public bool isLeftSpeaking;
}

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("Referensi UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Image portraitLeft;
    [SerializeField] private Image portraitRight;
    [SerializeField] private Text speakerNameText;
    [SerializeField] private Text dialogueText;

    [Header("Pengaturan Warna Nama Karakter")]
    [SerializeField] private Color warnaNamaMeimei = new Color(0.92f, 0.25f, 0.55f, 1f);
    [SerializeField] private Color warnaNamaFathir = new Color(0.15f, 0.45f, 0.90f, 1f);
    [SerializeField] private Color warnaNamaDefault = Color.black;

    [Header("Pengaturan Efek & Transisi")]
    [SerializeField] private float kecepatanKetik = 0.03f;
    [SerializeField] private float durasiFadePanel = 0.3f;
    [SerializeField] private float durasiFadeKarakter = 0.25f;

    public bool IsDialogueActive => isDialogueActive;

    private DialogueLine[] antreanDialog;
    private int indeksSekarang = 0;
    private bool isDialogueActive = false;
    private bool sedangMengetik = false;
    private bool sedangMenutup = false;
    private bool sudahMulaiDialog = false;
    private float jedaInput = 0f;

    private CanvasGroup panelCanvasGroup;
    private Coroutine coroutineKetik;
    private Coroutine coroutinePanel;
    private Coroutine coroutinePortraitKiri;
    private Coroutine coroutinePortraitKanan;
    private Rigidbody2D playerRb;

    private readonly Color warnaTerang = Color.white;
    private readonly Color warnaRedup = new Color(0.65f, 0.65f, 0.65f, 1f);

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (dialoguePanel != null)
        {
            panelCanvasGroup = dialoguePanel.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = dialoguePanel.AddComponent<CanvasGroup>();
            }
        }
    }

    private void Start()
    {
        if (!sudahMulaiDialog)
        {
            HideDialogueInstant();
        }
    }

    private void Update()
    {
        if (!isDialogueActive || sedangMenutup) return;

        if (jedaInput > 0f)
        {
            jedaInput -= Time.deltaTime;
            return;
        }

        bool inputLanjut =
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
            (Keyboard.current != null && (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame));

        if (inputLanjut)
        {
            LanjutDialog();
        }
    }

    public void StartDialogue(DialogueLine[] lines)
    {
        if (lines == null || lines.Length == 0) return;

        sudahMulaiDialog = true;
        sedangMenutup = false;
        antreanDialog = lines;
        indeksSekarang = 0;
        isDialogueActive = true;
        jedaInput = 0.25f;

        if (dialoguePanel != null)
        {
            if (!dialoguePanel.activeSelf)
            {
                if (panelCanvasGroup != null) panelCanvasGroup.alpha = 0f;
                dialoguePanel.SetActive(true);
            }

            if (coroutinePanel != null) StopCoroutine(coroutinePanel);
            coroutinePanel = StartCoroutine(FadePanel(1f, false));
        }

        BekukanPlayer(true);
        TampilkanBaris(indeksSekarang);
    }

    public void ShowDialogue(string text)
    {
        DialogueLine barisTunggal = new DialogueLine
        {
            speakerName = "",
            sentence = text,
            portraitLeft = null,
            portraitRight = null,
            isLeftSpeaking = true
        };
        StartDialogue(new DialogueLine[] { barisTunggal });
    }

    private void LanjutDialog()
    {
        if (sedangMengetik)
        {
            if (coroutineKetik != null) StopCoroutine(coroutineKetik);
            if (dialogueText != null) dialogueText.text = antreanDialog[indeksSekarang].sentence;
            sedangMengetik = false;
            return;
        }

        indeksSekarang++;

        if (indeksSekarang < antreanDialog.Length)
        {
            TampilkanBaris(indeksSekarang);
        }
        else
        {
            HideDialogue();
        }
    }

    private void TampilkanBaris(int indeks)
    {
        DialogueLine baris = antreanDialog[indeks];

        if (speakerNameText != null)
        {
            speakerNameText.text = baris.speakerName;
            speakerNameText.color = AmbilWarnaNama(baris.speakerName);
        }

        if (portraitLeft != null)
        {
            if (coroutinePortraitKiri != null) StopCoroutine(coroutinePortraitKiri);
            coroutinePortraitKiri = StartCoroutine(TransisiPortrait(portraitLeft, baris.portraitLeft, baris.isLeftSpeaking));
        }

        if (portraitRight != null)
        {
            if (coroutinePortraitKanan != null) StopCoroutine(coroutinePortraitKanan);
            coroutinePortraitKanan = StartCoroutine(TransisiPortrait(portraitRight, baris.portraitRight, !baris.isLeftSpeaking));
        }

        if (coroutineKetik != null) StopCoroutine(coroutineKetik);
        coroutineKetik = StartCoroutine(EfekKetik(baris.sentence));
    }

    private Color AmbilWarnaNama(string nama)
    {
        if (string.IsNullOrWhiteSpace(nama)) return warnaNamaDefault;

        string namaBersih = nama.Trim().ToLower();
        if (namaBersih == "meimei") return warnaNamaMeimei;
        if (namaBersih == "fathir") return warnaNamaFathir;

        return warnaNamaDefault;
    }

    private IEnumerator TransisiPortrait(Image img, Sprite targetSprite, bool sedangBicara)
    {
        if (targetSprite == null)
        {
            if (img.gameObject.activeSelf && img.color.a > 0.01f)
            {
                Color warnaAwal = img.color;
                float waktu = 0f;
                while (waktu < durasiFadeKarakter)
                {
                    waktu += Time.deltaTime;
                    float t = Mathf.Clamp01(waktu / durasiFadeKarakter);
                    img.color = new Color(warnaAwal.r, warnaAwal.g, warnaAwal.b, Mathf.Lerp(warnaAwal.a, 0f, t));
                    yield return null;
                }
            }

            img.sprite = null;
            img.color = new Color(1f, 1f, 1f, 0f);
            img.gameObject.SetActive(false);
            yield break;
        }

        Color targetWarna = sedangBicara ? warnaTerang : warnaRedup;

        if (!img.gameObject.activeSelf || img.color.a <= 0.05f)
        {
            img.sprite = targetSprite;
            img.color = new Color(targetWarna.r, targetWarna.g, targetWarna.b, 0f);
            img.gameObject.SetActive(true);

            float waktu = 0f;
            while (waktu < durasiFadeKarakter)
            {
                waktu += Time.deltaTime;
                float t = Mathf.Clamp01(waktu / durasiFadeKarakter);
                img.color = new Color(targetWarna.r, targetWarna.g, targetWarna.b, Mathf.Lerp(0f, 1f, t));
                yield return null;
            }
            img.color = targetWarna;
        }
        else if (img.sprite != targetSprite)
        {
            Color warnaAwal = img.color;
            float durasiSetengah = durasiFadeKarakter * 0.4f;
            float waktu = 0f;

            while (waktu < durasiSetengah)
            {
                waktu += Time.deltaTime;
                float t = Mathf.Clamp01(waktu / durasiSetengah);
                img.color = Color.Lerp(warnaAwal, new Color(targetWarna.r, targetWarna.g, targetWarna.b, 0.35f), t);
                yield return null;
            }

            img.sprite = targetSprite;
            waktu = 0f;

            while (waktu < durasiSetengah)
            {
                waktu += Time.deltaTime;
                float t = Mathf.Clamp01(waktu / durasiSetengah);
                img.color = Color.Lerp(new Color(targetWarna.r, targetWarna.g, targetWarna.b, 0.35f), targetWarna, t);
                yield return null;
            }
            img.color = targetWarna;
        }
        else
        {
            Color warnaAwal = img.color;
            float waktu = 0f;
            while (waktu < durasiFadeKarakter)
            {
                waktu += Time.deltaTime;
                float t = Mathf.Clamp01(waktu / durasiFadeKarakter);
                img.color = Color.Lerp(warnaAwal, targetWarna, t);
                yield return null;
            }
            img.color = targetWarna;
        }
    }

    private IEnumerator FadePanel(float targetAlpha, bool tutupSetelahSelesai)
    {
        if (panelCanvasGroup == null) yield break;

        float alphaAwal = panelCanvasGroup.alpha;
        float waktu = 0f;

        while (waktu < durasiFadePanel)
        {
            waktu += Time.deltaTime;
            float t = Mathf.Clamp01(waktu / durasiFadePanel);
            panelCanvasGroup.alpha = Mathf.Lerp(alphaAwal, targetAlpha, t);
            yield return null;
        }

        panelCanvasGroup.alpha = targetAlpha;

        if (tutupSetelahSelesai)
        {
            HideDialogueInstant();
        }
    }

    private IEnumerator EfekKetik(string kalimat)
    {
        sedangMengetik = true;
        if (dialogueText != null) dialogueText.text = "";

        foreach (char huruf in kalimat)
        {
            if (dialogueText != null) dialogueText.text += huruf;
            yield return new WaitForSeconds(kecepatanKetik);
        }

        sedangMengetik = false;
    }

    public void HideDialogue()
    {
        if (!isDialogueActive && (dialoguePanel == null || !dialoguePanel.activeSelf))
        {
            HideDialogueInstant();
            return;
        }

        if (sedangMenutup) return;
        sedangMenutup = true;
        sedangMengetik = false;

        if (coroutineKetik != null) StopCoroutine(coroutineKetik);
        if (coroutinePanel != null) StopCoroutine(coroutinePanel);

        coroutinePanel = StartCoroutine(FadePanel(0f, true));
    }

    private void HideDialogueInstant()
    {
        if (panelCanvasGroup != null) panelCanvasGroup.alpha = 0f;
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        if (portraitLeft != null)
        {
            portraitLeft.color = new Color(1f, 1f, 1f, 0f);
            portraitLeft.gameObject.SetActive(false);
        }

        if (portraitRight != null)
        {
            portraitRight.color = new Color(1f, 1f, 1f, 0f);
            portraitRight.gameObject.SetActive(false);
        }

        isDialogueActive = false;
        sedangMengetik = false;
        sedangMenutup = false;
        BekukanPlayer(false);
    }

    private void BekukanPlayer(bool bekukan)
    {
        if (playerRb == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerRb = player.GetComponent<Rigidbody2D>();
        }

        if (playerRb != null)
        {
            if (bekukan)
            {
                playerRb.linearVelocity = Vector2.zero;
                playerRb.constraints = RigidbodyConstraints2D.FreezeAll;
            }
            else
            {
                playerRb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
        }
    }
}