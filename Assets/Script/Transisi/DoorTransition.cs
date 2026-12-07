using UnityEngine;
using UnityEngine.InputSystem;

public class DoorTransition : MonoBehaviour
{
    [Header("Pengaturan Tujuan")]
    [SerializeField] private string namaSceneTujuan;
    [SerializeField] private string namaTitikSpawnTujuan;

    [Header("Mode Interaksi")]
    [SerializeField] private bool butuhTekanTombolE = false;
    [SerializeField] private GameObject interactPrompt;

    private bool playerDiPintu = false;
    private GameObject objekPlayer;

    private void Start()
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        if (butuhTekanTombolE && playerDiPintu && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            MasukPintu();
        }
    }

    private void MasukPintu()
    {
        BekukanPlayer();

        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.PindahScene(namaSceneTujuan, namaTitikSpawnTujuan);
        }
    }

    private void BekukanPlayer()
    {
        if (objekPlayer == null)
        {
            objekPlayer = GameObject.FindGameObjectWithTag("Player");
        }

        if (objekPlayer != null)
        {
            // 1. Hentikan kecepatan dan kunci posisi X & Y sepenuhnya
            Rigidbody2D rb = objekPlayer.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        objekPlayer = other.gameObject;
        playerDiPintu = true;

        if (butuhTekanTombolE)
        {
            if (interactPrompt != null) interactPrompt.SetActive(true);
        }
        else
        {
            MasukPintu();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerDiPintu = false;
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }
}