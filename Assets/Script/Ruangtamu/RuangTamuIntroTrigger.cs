using System.Collections;
using UnityEngine;

/// <summary>
/// Memutar dialog pembuka saat SceneRuangTamu pertama kali dimuat,
/// lalu memunculkan counter kenangan setelah dialog selesai.
/// </summary>
public class RuangTamuIntroTrigger : MonoBehaviour
{
    [Header("Dialog Pertama Kali di Ruang Tamu")]
    [SerializeField] private DialogueLine[] dialogAwalRuangTamu = new DialogueLine[]
    {
        new DialogueLine { speakerName = "Meimei", isLeftSpeaking = true,
            sentence = "Fathir? Kok kamu ada di sini? Tadi aku panggil-panggil dan rumah sepi banget..." },
        new DialogueLine { speakerName = "Fathir", isLeftSpeaking = false,
            sentence = "Akhirnya keluar kamar juga. Coba lihat sekeliling, Mei. Ada yang beda, kan?" },
        new DialogueLine { speakerName = "Meimei", isLeftSpeaking = true,
            sentence = "Iya... rasanya aneh. Mirip rumah kita, tapi bukan rumah kita. Ini sebenarnya di mana?" },
        new DialogueLine { speakerName = "Fathir", isLeftSpeaking = false,
            sentence = "Kita lagi di dalam mimpi. Namanya Ruang Kenangan, tempat yang sengaja aku buat buat kamu." },
        new DialogueLine { speakerName = "Meimei", isLeftSpeaking = true,
            sentence = "Buat aku? Kejutan apa nih? Jangan rahasia-rahasiaan dong!" },
        new DialogueLine { speakerName = "Fathir", isLeftSpeaking = false,
            sentence = "Ada hadiah spesial di akhir. Syaratnya, kumpulin 5 barang kenangan kita yang tersebar di ruangan ini." },
        new DialogueLine { speakerName = "Fathir", isLeftSpeaking = false,
            sentence = "Tiap barang nyimpen satu cerita kita. Kalau udah lengkap, temui aku lagi ya. Selamat mencari!" }
    };

    [SerializeField] private float jedaMulai = 0.6f;

    // static: dialog pembuka hanya diputar sekali, tidak diulang saat kembali dari SceneKamar.
    private static bool sudahMunculDiRuangTamu = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatus()
    {
        sudahMunculDiRuangTamu = false;
    }

    private IEnumerator Start()
    {
        if (!sudahMunculDiRuangTamu)
        {
            // Beri waktu agar fade-in scene selesai dulu.
            yield return new WaitForSecondsRealtime(jedaMulai);

            if (DialogueManager.Instance != null &&
                dialogAwalRuangTamu != null &&
                dialogAwalRuangTamu.Length > 0)
            {
                sudahMunculDiRuangTamu = true;
                DialogueManager.Instance.StartDialogue(dialogAwalRuangTamu);

                // IsDialogueActive baru false setelah baris terakhir ditutup
                // DAN panel dialog selesai fade-out.
                yield return new WaitUntil(() => !DialogueManager.Instance.IsDialogueActive);
            }
        }

        if (MemoryQuestManager.Instance != null)
        {
            MemoryQuestManager.Instance.TampilkanCounter();
        }
    }
}