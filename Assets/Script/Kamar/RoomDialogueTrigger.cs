using System.Collections;
using UnityEngine;

public class RoomDialogueTrigger : MonoBehaviour
{
    [Header("Isi Percakapan Kamar")]
    [SerializeField] private DialogueLine[] percakapanKamar = new DialogueLine[]
    {
        new DialogueLine
        {
            speakerName = "Meimei",
            sentence = "Hoaaam... jam berapa sih ini? Perasaan baru merem bentar, tapi kepala masih agak berat.",
            isLeftSpeaking = true
        },
        new DialogueLine
        {
            speakerName = "Meimei",
            sentence = "Eh, bentar... tumben banget rumah sepi kayak gini. Pada ke mana, ya?",
            isLeftSpeaking = true
        },
        new DialogueLine
        {
            speakerName = "Meimei",
            sentence = "Tadi kayaknya sempat kedengeran suara dari arah ruang tamu deh...",
            isLeftSpeaking = true
        },
        new DialogueLine
        {
            speakerName = "Meimei",
            sentence = "Coba keluar bentar ah, sekalian ngecek ada siapa di luar.",
            isLeftSpeaking = true
        }
    };

    [SerializeField] private float jedaMulai = 0.6f;

    private static bool sudahPernahMuncul = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatus()
    {
        sudahPernahMuncul = false;
    }

    private IEnumerator Start()
    {
        if (sudahPernahMuncul) yield break;

        yield return new WaitForSecondsRealtime(jedaMulai);

        if (DialogueManager.Instance != null && percakapanKamar != null && percakapanKamar.Length > 0)
        {
            sudahPernahMuncul = true;
            DialogueManager.Instance.StartDialogue(percakapanKamar);
        }
        else
        {
            Debug.LogWarning("Dialog kamar gagal muncul: cek DialogueManager di Canvas atau isi Percakapan Kamar.");
        }
    }
}