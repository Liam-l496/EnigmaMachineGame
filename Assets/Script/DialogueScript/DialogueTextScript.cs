using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using JetBrains.Annotations;
using System;

public class DialogueTextScript : MonoBehaviour
{

    public TextMeshProUGUI textComponent;
    // public string[] lines;
    public string dialogueLine;
    public float textSpeed;

    private int index;

    [Header("Dialogue Script Manager")]
    private DialogueManagerScript dialogueManagerScript; 

    // Start is called before the first frame update
    void Start()
    {
        dialogueManagerScript = GetComponent<DialogueManagerScript>();
    }
    
    public void UpdateDialogueLine(string newLine)
    {
        dialogueLine = newLine;
    } 

    public void StartDialogue()
    {
        textComponent.text = string.Empty;
        StartCoroutine(TypeLine());
    }

    public void PrintWholeDialogue()
    {
        StopAllCoroutines();
        textComponent.text = dialogueLine;
        dialogueManagerScript.dialogueFinished = true;
    }

    IEnumerator TypeLine()
    {
        dialogueManagerScript.dialogueFinished = false;
        foreach (char c in dialogueLine.ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        dialogueManagerScript.dialogueFinished = true;
    }
}
