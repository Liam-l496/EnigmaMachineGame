using System.Collections;
using System;
using UnityEngine;
using TMPro;
using UnityEngine.Localization.Settings;

[RequireComponent(typeof(RectTransform))]
public class MeldeblockUIScript : MonoBehaviour
{
    public static MeldeblockUIScript Instance;

    [Header("Text Box")]
    [SerializeField] private TMP_Text HeaderText;
    [SerializeField] private TMP_Text BodyText;

    [Header("Slide Animation Settings")]
    [Tooltip("How far left (in UI units) the note moves to be completely off-screen.")]
    [SerializeField] private float offscreenOffsetX = -1500f;
    [SerializeField] private float slideDuration = 0.35f;
    [SerializeField] private bool startHidden = true;

    private RectTransform rectTransform;
    private Vector2 shownPosition;
    private Vector2 hiddenPosition;
    private Coroutine slideCoroutine;
    private bool isInitialized;

    [Header("Previous Values")]
    private string previousHeader = "";
    private string previousBody = "";

    [Header("Sound")]
    public AudioClip FlipSound;

    private void Awake()
    {
        InitializePositions();

        if (startHidden)
        {
            rectTransform.anchoredPosition = hiddenPosition;
            gameObject.SetActive(false);
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    private void InitializePositions()
    {
        if (isInitialized) return;

        rectTransform = GetComponent<RectTransform>();
        // Captures wherever you placed the Meldeblock in the Canvas editor as its resting spot
        shownPosition = rectTransform.anchoredPosition;
        hiddenPosition = new Vector2(shownPosition.x + offscreenOffsetX, shownPosition.y);
        isInitialized = true;
    }

    /// <summary>
    /// Populates the Meldeblock fields and slides the UI panel back into view from the left.
    /// </summary>
    public void ShowMessage(string headerText, string bodyText, bool addToExisting = false)
    {
        gameObject.SetActive(true);
        InitializePositions();

        if (headerText != null && HeaderText != null)
        {
            previousHeader = HeaderText.text;
            headerText = headerText.Replace("\\n", "\n");
            if (addToExisting) HeaderText.text += (Environment.NewLine + headerText);  
            else HeaderText.text = headerText;
        } 
        if (bodyText != null && BodyText != null) 
        {
            previousBody = BodyText.text;
            bodyText = bodyText.Replace("\\n", "\n");
            if (addToExisting) BodyText.text += (Environment.NewLine + bodyText); 
            else BodyText.text = bodyText;
        }

        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideRoutine(shownPosition, deactivateOnComplete: false));
    }

    public void RevertBackMessage()
    {
        ShowMessage(previousHeader, previousBody, false);
        print("REVERTING BACK MESSAGE");
    }

    public void ShowMessageCSV(string headerTextCSV, string bodyTextCSV, bool addToExisting = false)
    {
        // Activate the GameObject BEFORE starting any coroutine on this script
        gameObject.SetActive(true);
        StartCoroutine(GetTextFromCSV(headerTextCSV, bodyTextCSV, addToExisting));
    }

    public IEnumerator GetTextFromCSV(string headerTextCSV, string bodyTextCSV, bool addToExisting = false)
    {
        yield return LocalizationSettings.InitializationOperation;
        InitializePositions();

        string headerText = "";
        string bodyText = "";

        if (!string.IsNullOrEmpty(headerTextCSV) && headerTextCSV != "SKIP")
        {
            print(headerTextCSV);
            var headerOp = LocalizationSettings.StringDatabase.GetLocalizedStringAsync("Dialogue", headerTextCSV);
            yield return headerOp;
            headerText = headerOp.Result;
        }

        if (!string.IsNullOrEmpty(bodyTextCSV) && bodyTextCSV != "SKIP")
        {
            var bodyOp = LocalizationSettings.StringDatabase.GetLocalizedStringAsync("Dialogue", bodyTextCSV);
            yield return bodyOp;
            bodyText = bodyOp.Result;
        }

        ShowMessage(headerText, bodyText, addToExisting);
    }

    /// <summary>
    /// Slides the UI panel off-screen to the left, then deactivates it.
    /// </summary>
    public void Hide()
    {
        if (!gameObject.activeInHierarchy) return;

        InitializePositions();
        // SoundEffectManagerScript.Instance.PlaySoundFXClip(FlipSound, transform, 1f);

        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideRoutine(hiddenPosition, deactivateOnComplete: true));
    }

    private IEnumerator SlideRoutine(Vector2 targetPosition, bool deactivateOnComplete)
    {
        Vector2 startPosition = rectTransform.anchoredPosition;
        float elapsed = 0f;

        SoundEffectManagerScript.Instance.PlaySoundFXClip(FlipSound, transform, 1f);

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime; // Works even if game time is paused
            float t = Mathf.Clamp01(elapsed / slideDuration);
            float easedT = Mathf.SmoothStep(0f, 1f, t);

            rectTransform.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, easedT);
            yield return null;
        }

        rectTransform.anchoredPosition = targetPosition;
        slideCoroutine = null;

        if (deactivateOnComplete)
        {
            gameObject.SetActive(false);
        }
    }


////    Hide then appear again with new message


    public void HideAndShowNewMessage(string headerTextCSV, string bodyTextCSV)
    {
        gameObject.SetActive(true);
        InitializePositions();

        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideRoutineTemporarily(hiddenPosition, deactivateOnComplete: true, headerTextCSV, bodyTextCSV));
    }

    private IEnumerator SlideRoutineTemporarily(Vector2 targetPosition, bool deactivateOnComplete, string headerTextCSV, string bodyTextCSV)
    {
        gameObject.SetActive(true);

        Vector2 startPosition = rectTransform.anchoredPosition;
        float elapsed = 0f;

        SoundEffectManagerScript.Instance.PlaySoundFXClip(FlipSound, transform, 1f);

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime; // Works even if game time is paused
            float t = Mathf.Clamp01(elapsed / slideDuration);
            float easedT = Mathf.SmoothStep(0f, 1f, t);

            rectTransform.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, easedT);
            yield return null;
        }

        rectTransform.anchoredPosition = targetPosition;
        slideCoroutine = null;

        if (deactivateOnComplete)
        {
            gameObject.SetActive(true);
            StartCoroutine(GetTextFromCSV(headerTextCSV, bodyTextCSV));
        }
    }
}