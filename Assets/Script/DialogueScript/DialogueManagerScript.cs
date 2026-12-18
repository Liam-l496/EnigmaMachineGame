using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class DialogueManagerScript : MonoBehaviour
{

    public static DialogueManagerScript Instance;

    public static event Action<bool> StoryModeActive;

    [Header("Starting Dialogue")]
    public string startingDialogueKey = "P01_INTRO_001";

    [Header("Current Dialogue")]
    public string currentDialogueKey;
    public string currentDialogueString;
    public bool dialogueFinished = true;

    private DialogueTextScript dialogueTextScript;
    private DialogueEventManagerScript eventManager;

    [SerializeField] bool isLoadingDialogue;

    public bool eventLoadDialogue = false;
    public bool newDialogue = false;
    public bool cutInDialogue = false;
    public bool clicked = false;

    public Queue<string> dialogueQueue = new Queue<string>(); 

    [Header("Sound")]
    public AudioClip[] ManDialogueArray;
    public float volume = 0.5f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    void Start()
    {
        dialogueTextScript = GetComponent<DialogueTextScript>();
        eventManager = GetComponent<DialogueEventManagerScript>();

        // Tell the event manager which dialogue to start with.
        eventManager.SetNextDialogue(startingDialogueKey);
        newDialogue = true;
        StoryModeActive?.Invoke(true);
    }
    public void StoryModeFinish()
    {
        StoryModeActive?.Invoke(false);
    }

    void LateUpdate()
    {
        if (newDialogue)
        {
            newDialogue = false;
            dialogueFinished = false;
            print("PRINTING STATEMENT and UPDATING EVENT");
            StartCoroutine(GetNextDialogueAndUpdateEvent());
        }

        if (dialogueFinished && dialogueQueue.Count == 0) {
            eventManager.currentFunction?.Invoke();
            if (cutInDialogue)
            {
                StartCoroutine(GetNextDialogue());
                dialogueFinished = false;
                cutInDialogue = false;
                
            }
        }

        if (Input.GetMouseButtonDown(0) && !newDialogue)
        {
            if (dialogueFinished)
            {
                if (dialogueQueue.Count > 0)
                {
                    print("PRINTING JUST NEW STATEMENT");
                    StartCoroutine(GetNextDialogue());
                }
                else {
                    print("CLICK");
                    clicked = true;
                }
            }
            else
            {
                dialogueTextScript.PrintWholeDialogue();
            }
        }
    }


    public IEnumerator GetNextDialogue()
    {
        isLoadingDialogue = true;

        // Wait until Unity's localisation system is ready.
        yield return LocalizationSettings.InitializationOperation;

        // Ask the event manager which dialogue should play next.
        if (dialogueQueue.Count <= 0 ) yield break;

        currentDialogueKey = dialogueQueue.Dequeue();

        // No next dialogue means the sequence has ended.
        if (string.IsNullOrEmpty(currentDialogueKey))
        {
            isLoadingDialogue = false;
            yield break;
        }
        
        if (currentDialogueKey == "Pause")
        {
            yield break;
        }

        if (currentDialogueKey == "HIDE")
        {
            dialogueTextScript.HideDialogueBox();
            yield break;
        }

        if (dialogueTextScript.hidden)
        {
            dialogueTextScript.ShowDialogueBox();
        }

        // Retrieve the translated text using the current Locale.
        var handle = LocalizationSettings.StringDatabase
            .GetLocalizedStringAsync("Dialogue", currentDialogueKey);

        yield return handle;

        currentDialogueString = handle.Result;

        SoundEffectManagerScript.Instance.PlaySoundFXClip(ManDialogueArray, transform, volume);

        UpdateText(handle.Result);
    }


    public IEnumerator GetNextDialogueAndUpdateEvent()
    {

        UpdateEvent();
        isLoadingDialogue = true;

        // Wait until Unity's localisation system is ready.
        yield return LocalizationSettings.InitializationOperation;

        // Ask the event manager which dialogue should play next.

        if (dialogueQueue.Count <= 0 ) yield break;

        currentDialogueKey = dialogueQueue.Dequeue();

        // No next dialogue means the sequence has ended.
        if (string.IsNullOrEmpty(currentDialogueKey))
        {
            isLoadingDialogue = false;
            yield break;
        }

        if (currentDialogueKey == "Pause")
        {
            yield break;
        }

        if (currentDialogueKey == "HIDE")
        {
            dialogueTextScript.HideDialogueBox();
            yield break;
        }

        if (dialogueTextScript.hidden)
        {
            dialogueTextScript.ShowDialogueBox();
        }


        // Retrieve the translated text using the current Locale.
        var handle = LocalizationSettings.StringDatabase
            .GetLocalizedStringAsync("Dialogue", currentDialogueKey);

        yield return handle;

        currentDialogueString = handle.Result;

        Debug.Log("Playing dialogue: " + currentDialogueKey);

        SoundEffectManagerScript.Instance.PlaySoundFXClip(ManDialogueArray, transform, volume);

        UpdateText(handle.Result);
    }

    public void UpdateEvent()
    {
        // Update the machine and other game settings.
        eventManager.MoveNextFunction();
        eventManager.DisableAllEnigma();
    }

    public void UpdateText(string result)
    {
        // Display the dialogue.
        dialogueTextScript.UpdateDialogueLine(result);
        dialogueTextScript.StartDialogue();

        isLoadingDialogue = false;
    }
}
