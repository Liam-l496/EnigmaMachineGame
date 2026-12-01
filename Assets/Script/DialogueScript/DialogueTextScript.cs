// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using TMPro;
// using JetBrains.Annotations;
// using System;

// public class DialogueTextScript : MonoBehaviour
// {

//     public TextMeshProUGUI textComponent;
//     // public string[] lines;
//     public string dialogueLine;
//     public float textSpeed;

//     private int index;

//     [Header("Dialogue Script Manager")]
//     private DialogueManagerScript dialogueManagerScript; 

//     // Start is called before the first frame update
//     void Start()
//     {
//         dialogueManagerScript = GetComponent<DialogueManagerScript>();
//     }
    
//     public void UpdateDialogueLine(string newLine)
//     {
//         dialogueLine = newLine;
//     } 

//     public void StartDialogue()
//     {
//         textComponent.text = string.Empty;
//         StartCoroutine(TypeLine());
//     }

//     public void PrintWholeDialogue()
//     {
//         StopAllCoroutines();
//         textComponent.text = dialogueLine;
//         dialogueManagerScript.dialogueFinished = true;
//     }

//     IEnumerator TypeLine()
//     {
//         dialogueManagerScript.dialogueFinished = false;
//         foreach (char c in dialogueLine.ToCharArray())
//         {
//             textComponent.text += c;
//             yield return new WaitForSeconds(textSpeed);
//         }

//         dialogueManagerScript.dialogueFinished = true;
//     }
// }



using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueTextScript : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string dialogueLine;
    public float textSpeed;

    private int index;

    [Header("Dialogue Script Manager")]
    private DialogueManagerScript dialogueManagerScript;

    [Header("Dialogue Box Animation")]
    [SerializeField] private RectTransform dialogueBox;

    [SerializeField] private float animationDuration = 0.4f;

    [SerializeField] private float moveDownDistance = 500f;

    private Vector2 originalPosition;

    private CanvasGroup canvasGroup;

    private Coroutine activeAnimation;

    public bool hidden = true;

    private void Start()
    {
        dialogueManagerScript = GetComponent<DialogueManagerScript>();

        if (dialogueBox == null)
            dialogueBox = transform.parent.GetComponent<RectTransform>();

        originalPosition = dialogueBox.anchoredPosition;

        // CanvasGroup allows the entire dialogue box to fade.
        canvasGroup = dialogueBox.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = dialogueBox.gameObject.AddComponent<CanvasGroup>();

        HideDialogueBox();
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

    // ==========================================
    // MOVE ANIMATION
    // ==========================================

    public void HideDialogueBox()
    {
        if (hidden) return;
        StartAnimation(MoveDialogueBox(
            originalPosition + Vector2.down * moveDownDistance
        ));
        hidden = true;
    }

    public void ShowDialogueBox()
    {
        if (!hidden) return;
        StartAnimation(MoveDialogueBox(originalPosition));
        hidden = false;
    }

    private IEnumerator MoveDialogueBox(Vector2 targetPosition)
    {
        Vector2 startPosition = dialogueBox.anchoredPosition;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / animationDuration);

            // Smooth animation
            t = Mathf.SmoothStep(0f, 1f, t);

            dialogueBox.anchoredPosition =
                Vector2.Lerp(startPosition, targetPosition, t);

            yield return null;
        }

        dialogueBox.anchoredPosition = targetPosition;
    }

    // ==========================================
    // FADE ANIMATION
    // ==========================================

    public void FadeOutDialogueBox()
    {
        StartAnimation(FadeDialogueBox(0f));
    }

    public void FadeInDialogueBox()
    {
        StartAnimation(FadeDialogueBox(1f));
    }

    private IEnumerator FadeDialogueBox(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / animationDuration);

            t = Mathf.SmoothStep(0f, 1f, t);

            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        // Prevent interaction with an invisible dialogue box.
        canvasGroup.interactable = targetAlpha > 0f;
        canvasGroup.blocksRaycasts = targetAlpha > 0f;
    }

    // ==========================================
    // ANIMATION MANAGEMENT
    // ==========================================

    private void StartAnimation(IEnumerator animation)
    {
        if (activeAnimation != null)
            StopCoroutine(activeAnimation);

        activeAnimation = StartCoroutine(animation);
    }
}
