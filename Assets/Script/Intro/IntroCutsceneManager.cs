using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[System.Serializable]
public struct BarisIntro
{
    public string namaPembicara;
    [TextArea(2, 4)]
    public string teksDialog;
    public Sprite ilustrasiCG; // Opsional: isi jika gambar di tengah berubah pada baris ini
}

public class IntroCutsceneManager : MonoBehaviour
{
    [Header("Referensi UI (Legacy Text)")]
    [SerializeField] private Image cgIllustration;
    [SerializeField] private Text speakerNameText;
    [SerializeField] private Text monologueText;

    [Header("Pengaturan Cutscene")]
    [SerializeField] private BarisIntro[] daftarDialog;
    [SerializeField] private float kecepatanKetik = 0.035f;
    [SerializeField] private string namaSceneTujuan = "SceneWorld";

    private int indeksSekarang = 0;
    private bool sedangMengetik = false;
    private bool sudahPindahScene = false;
    private float jedaAwalInput = 0.35f;
    private Coroutine coroutineKetik;

    private void Start()
    {
        if (daftarDialog != null && daftarDialog.Length > 0)
        {
            TampilkanBaris(0);
        }
        else
        {
            PindahKeGameplay();
        }
    }

    private void Update()
    {
        if (sudahPindahScene) return;

        if (jedaAwalInput > 0f)
        {
            jedaAwalInput -= Time.deltaTime;
            return;
        }

        bool adaInputLanjut =
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
            (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame));

        if (adaInputLanjut)
        {
            ProsesLanjut();
        }
    }

    private void ProsesLanjut()
    {
        if (sedangMengetik)
        {
            if (coroutineKetik != null) StopCoroutine(coroutineKetik);
            monologueText.text = daftarDialog[indeksSekarang].teksDialog;
            sedangMengetik = false;
            return;
        }

        indeksSekarang++;

        if (indeksSekarang < daftarDialog.Length)
        {
            TampilkanBaris(indeksSekarang);
        }
        else
        {
            PindahKeGameplay();
        }
    }

    private void TampilkanBaris(int indeks)
    {
        BarisIntro baris = daftarDialog[indeks];

        if (speakerNameText != null)
        {
            speakerNameText.text = baris.namaPembicara;
        }

        if (cgIllustration != null && baris.ilustrasiCG != null)
        {
            cgIllustration.sprite = baris.ilustrasiCG;
        }

        if (coroutineKetik != null) StopCoroutine(coroutineKetik);
        coroutineKetik = StartCoroutine(EfekKetik(baris.teksDialog));
    }

    private IEnumerator EfekKetik(string kalimat)
    {
        sedangMengetik = true;
        monologueText.text = "";

        foreach (char huruf in kalimat)
        {
            monologueText.text += huruf;
            yield return new WaitForSeconds(kecepatanKetik);
        }

        sedangMengetik = false;
    }

    private void PindahKeGameplay()
    {
        sudahPindahScene = true;

        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.PindahScene(namaSceneTujuan);
        }
        else
        {
            SceneManager.LoadScene(namaSceneTujuan);
        }
    }
}