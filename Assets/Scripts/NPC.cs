using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.Events;

[System.Serializable]
public class DialogueLine
{
    public string message;
    public float typingSpeed = 0.05f;
    public float talkingSoundInterval = 0.08f; // how often the talking sound plays
}

public class NPC : MonoBehaviour
{
    public GameObject dialogueBox;
    public TMP_Text dialogueText;
    public DialogueLine[] lines;
    public UnityEvent onDialogueEnd;

    [Header("Talking Sounds")]
    public AudioClip[] talkingSounds; // assign random garbled sounds here
    public float talkingVolume = 1f;

    private bool playerInRange = false;
    private bool isTyping = false;
    private int currentLine = 0;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume = talkingVolume;
    }

    void Update()
    {
        if (playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (isTyping)
            {
                StopAllCoroutines();
                dialogueText.text = lines[currentLine].message;
                isTyping = false;
                return;
            }

            if (!dialogueBox.activeSelf)
            {
                currentLine = 0;
                dialogueBox.SetActive(true);
                StartCoroutine(TypeText());
                return;
            }

            currentLine++;

            if (currentLine >= lines.Length)
            {
                dialogueBox.SetActive(false);
                currentLine = 0;
                onDialogueEnd.Invoke();
                return;
            }

            StartCoroutine(TypeText());
        }
    }

    IEnumerator TypeText()
    {
        isTyping = true;
        dialogueText.text = "";
        float soundTimer = 0f;

        foreach (char letter in lines[currentLine].message)
        {
            dialogueText.text += letter;

            // play talking sound at interval
            soundTimer += lines[currentLine].typingSpeed;
            if (soundTimer >= lines[currentLine].talkingSoundInterval)
            {
                PlayTalkingSound();
                soundTimer = 0f;
            }

            yield return new WaitForSeconds(lines[currentLine].typingSpeed);
        }

        isTyping = false;
    }

    void PlayTalkingSound()
    {
        if (talkingSounds == null || talkingSounds.Length == 0) return;
        AudioClip clip = talkingSounds[Random.Range(0, talkingSounds.Length)];
        if (clip != null)
            audioSource.PlayOneShot(clip, talkingVolume);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            StopAllCoroutines();
            dialogueBox.SetActive(false);
            currentLine = 0;
            isTyping = false;
        }
    }
}