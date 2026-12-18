using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
using TMPro;

using System.Linq;

public class ShowDescriptionScript : MonoBehaviour
{
    public static ShowDescriptionScript Instance;

    [SerializeField] GameObject HideButton;

    [Serializable]
    public struct InfoBoxConfig
    {
        public string localizationKey; // Base key (e.g. "Sword_Desc_") or exact key if alwaysAppear is true
        public bool alwaysAppear;      // If true, uses localizationKey directly without adding a random number
        public Vector2 boxPosition;    // Screen/Canvas position of this box
        public float boxWidth;         // Fixed width of this box (height adjusts automatically)
    }

    [Serializable]
    public struct ObjectEntry
    {
        public string objectName;
        public int maxCount;           // Number of random variations available (e.g., 5 picks from 0..4)
        public InfoBoxConfig[] boxes;  // Directly holds the boxes for this object
    }

    // aaaa

    private Dictionary<String, int> objectCounterMax = new Dictionary<string, int>();

    private Dictionary<String, String> convertObjectName = new Dictionary<string, string>
    {
        {"rotor1", "Rotor"},
        {"rotor2", "Rotor"},
        {"rotor3", "Rotor"},
        {"rotor4", "Rotor"},
        {"rotor5", "Rotor"},
        {"bulb", "Bulb"},
        {"keysheet", "Key Sheet"},
        {"PowerInteractable", "Power Knob"},
        {"GreenGlass", "Zellonplatte"},
        {"Instruction", "Instruction Sheet"},
        {"ExtraPlug", "Plug Board"},
        {"KeySwitchBottom", "Key Switch"},
        {"KeySwitchMiddle", "Key Switch"},
        {"KeySwitchTop", "Key Switch"},
        {"BackWall", "Ratchet and Pawl"},
        {"Reflector", "Reflector"}
    };

    private Dictionary<string, List<int>> objectDescriptionCounter = new Dictionary<string, List<int>>();

    [Header("Database Setup (Editable in Inspector)")]
    [SerializeField] private List<ObjectEntry> objectEntries = new List<ObjectEntry>();

    [Header("UI References")]
    [SerializeField] private RectTransform boxesContainer; // Invisible full-screen RectTransform on your Canvas
    [SerializeField] private GameObject descriptionBoxPrefab;

    [Header("Box Layout & Animation")]
    [SerializeField] private Vector2 textPadding = new Vector2(15f, 15f); // Horizontal (X) and Vertical (Y) inner padding
    [SerializeField] private float fadeDuration = 0.25f;

    // Store the full ObjectEntry so maxCount is accessible alongside boxes
    private Dictionary<string, ObjectEntry> objectDescription = new Dictionary<string, ObjectEntry>();
    private readonly List<GameObject> activeBoxes = new List<GameObject>();

    // Track seen random indices per object so objects don't block each other's numbers
    private readonly Dictionary<string, List<int>> alreadySeenByObject = new Dictionary<string, List<int>>();

    private CanvasGroup containerCanvasGroup;
    private Coroutine activeSequenceCoroutine;

    [Header("Set Description Active")]
    private bool _showDescription = true;
    public bool ShowDescription
    {
        get => _showDescription;
        set
        {
            if (_showDescription == value) return;
            _showDescription = value;
            UpdateShowDescription();
        }
    }

    [Header("Set Hide Button")]
    private bool _showHideButton = false;
    public bool ShowHideButton
    {
        get => _showHideButton;
        set
        {
            if (_showHideButton == value) return;
            _showHideButton = value;
            UpdateHideButton(value);
        }
    }

    [Header("Story Mode Active")]
    public bool storyModeActive = false;

    private void UpdateHideButton(bool newState)
    {
        var held = PlayerPickUpScript.Instance.heldObject;
        string interacting = ExtraDetailScript.Instance.CurrentInteracting;

        print($"NEW SHOW DESCRIPTION NEW STATE BEFORE = {newState}");

        bool hasHeld = held != null;
        bool hasInteracting = !string.IsNullOrEmpty(interacting);

        if (hasHeld || hasInteracting)
        {
            print($"DESCRIPTION held: '{held}' || interacting: '{interacting}' __");
            newState = true;
        }

        print($"NEW SHOW DESCRIPTION NEW STATE AFTER = {newState}");
        HideButton.SetActive(newState);
    }

    private void UpdateShowDescription()
    {
        if (!ShowDescription)
        {
            ClearCurrentBoxes();
        }
        else if (PlayerPickUpScript.Instance.heldObject != null)
        {
            DisplayDescription(PlayerPickUpScript.Instance.heldObject.interactableName);
        }
        else if (ExtraDetailScript.Instance.CurrentInteracting != null)
        {
            DisplayDescription(ExtraDetailScript.Instance.CurrentInteracting);
        }
    }

    private void Awake()
    {
        foreach (ObjectEntry entry in objectEntries)
        {
            if (!objectDescription.ContainsKey(entry.objectName))
            {
                objectDescription.Add(entry.objectName, entry);
                if (convertObjectName.ContainsKey(entry.objectName)) {
                    objectDescriptionCounter[convertObjectName[entry.objectName]] = new List<int>();
                    objectCounterMax[convertObjectName[entry.objectName]] = entry.maxCount;
                }
            }
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (boxesContainer != null)
        {
            containerCanvasGroup = boxesContainer.GetComponent<CanvasGroup>();
            if (containerCanvasGroup == null)
            {
                containerCanvasGroup = boxesContainer.gameObject.AddComponent<CanvasGroup>();
            }
            containerCanvasGroup.alpha = 0f;
            containerCanvasGroup.blocksRaycasts = false;
        }
    }

    public void DisplayDescription(string objectName)
    {
        if (activeSequenceCoroutine != null)
        {
            StopCoroutine(activeSequenceCoroutine);
        }
        if (storyModeActive)
        {
            return;
        }
        ShowHideButton = true;
        if (!ShowDescription) return;
        activeSequenceCoroutine = StartCoroutine(GetDisplayDescription(objectName));
    }

    private IEnumerator GetDisplayDescription(string objectName)
    {
        yield return LocalizationSettings.InitializationOperation;

        if (!objectDescription.TryGetValue(objectName, out ObjectEntry entry))
        {
            yield break;
        }

        InfoBoxConfig[] boxes = entry.boxes;
        string[] translatedDescriptions = new string[boxes.Length];

        for (int i = 0; i < boxes.Length; i++)
        {
            // Use the exact key if alwaysAppear is checked; otherwise append a random unseen index
            string keyToLookup = boxes[i].alwaysAppear
                ? boxes[i].localizationKey
                : ReturnRandomText(objectName, boxes[i].localizationKey, entry.maxCount);

            var handle = LocalizationSettings.StringDatabase.GetLocalizedStringAsync("Dialogue", keyToLookup);
            yield return handle;

            translatedDescriptions[i] = handle.Result;
        }

        PrintDictionary();

        if (activeBoxes.Count > 0 && containerCanvasGroup != null && containerCanvasGroup.alpha > 0f)
        {
            yield return StartCoroutine(FadeCanvasGroup(0f, fadeDuration));
        }

        SpawnBoxes(boxes, translatedDescriptions);

        if (containerCanvasGroup != null)
        {
            yield return StartCoroutine(FadeCanvasGroup(1f, fadeDuration));
        }
    }

    private void SpawnBoxes(InfoBoxConfig[] boxes, string[] descriptionArray)
    {
        DestroyActiveBoxesImmediate();

        for (int i = 0; i < descriptionArray.Length; i++)
        {
            InfoBoxConfig boxConfig = boxes[i];

            GameObject newBox = Instantiate(descriptionBoxPrefab, boxesContainer);
            activeBoxes.Add(newBox);

            // 1. Configure VerticalLayoutGroup on the outer box so it drives the child text width and wraps its height
            VerticalLayoutGroup layoutGroup = newBox.GetComponent<VerticalLayoutGroup>();
            if (layoutGroup == null)
            {
                layoutGroup = newBox.AddComponent<VerticalLayoutGroup>();
            }
            layoutGroup.padding = new RectOffset(
                Mathf.RoundToInt(textPadding.x),
                Mathf.RoundToInt(textPadding.x),
                Mathf.RoundToInt(textPadding.y),
                Mathf.RoundToInt(textPadding.y)
            );
            layoutGroup.childControlWidth = true;
            layoutGroup.childControlHeight = true;
            layoutGroup.childForceExpandWidth = true;
            layoutGroup.childForceExpandHeight = false;

            // 2. Configure ContentSizeFitter so width stays fixed while height fits the text
            ContentSizeFitter sizeFitter = newBox.GetComponent<ContentSizeFitter>();
            if (sizeFitter == null)
            {
                sizeFitter = newBox.AddComponent<ContentSizeFitter>();
            }
            sizeFitter.enabled = true;
            sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // 3. Apply position and your chosen width
            RectTransform boxRect = newBox.GetComponent<RectTransform>();
            if (boxRect != null)
            {
                boxRect.localScale = Vector3.one;
                boxRect.anchoredPosition = boxConfig.boxPosition;
                boxRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, boxConfig.boxWidth);
            }

            // 4. Populate text and enable wrapping
            TextMeshProUGUI textComponent = newBox.GetComponentInChildren<TextMeshProUGUI>(true);
            if (textComponent != null)
            {
                textComponent.enableWordWrapping = true;
                textComponent.text = descriptionArray[i];
            }

            // 5. Force Unity's layout system to calculate the exact height immediately
            if (boxRect != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(boxRect);
            }
        }
    }

    public void ClearCurrentBoxes()
    {
        if (activeSequenceCoroutine != null)
        {
            StopCoroutine(activeSequenceCoroutine);
        }
        if (storyModeActive)
        {
            return;
        }
        print("Hiding Sheet");
        ShowHideButton = false;
        UpdateHideButton(false); 
        activeSequenceCoroutine = StartCoroutine(FadeOutAndClearRoutine());
    }

    private IEnumerator FadeOutAndClearRoutine()
    {
        if (containerCanvasGroup != null && activeBoxes.Count > 0)
        {
            yield return StartCoroutine(FadeCanvasGroup(0f, fadeDuration));
        }
        DestroyActiveBoxesImmediate();
    }

    private void DestroyActiveBoxesImmediate()
    {
        foreach (GameObject box in activeBoxes)
        {
            Destroy(box);
        }
        activeBoxes.Clear();
    }

    private IEnumerator FadeCanvasGroup(float targetAlpha, float duration)
    {
        if (containerCanvasGroup == null) yield break;

        float startAlpha = containerCanvasGroup.alpha;
        if (Mathf.Approximately(startAlpha, targetAlpha) || duration <= 0f)
        {
            containerCanvasGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            containerCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        containerCanvasGroup.alpha = targetAlpha;
    }

    private int ReturnRandomUnseenValue(string objectName, int maxCount)
    {
        if (maxCount <= 0) return 0;

        if (!alreadySeenByObject.TryGetValue(objectName, out List<int> seenList))
        {
            seenList = new List<int>();
            alreadySeenByObject[objectName] = seenList;
        }

        // Prevent an infinite loop once every variation for this object has been seen
        if (seenList.Count >= maxCount)
        {
            seenList.Clear();
        }

        int randomNumber = UnityEngine.Random.Range(0, maxCount);
        while (seenList.Contains(randomNumber))
        {
            randomNumber = UnityEngine.Random.Range(0, maxCount);
        }

        seenList.Add(randomNumber);
        return randomNumber;
    }

    private string ReturnRandomText(string objectName, string starterText, int maxCount)
    {
        int randomNumber = ReturnRandomUnseenValue(objectName, maxCount);
        AddToCounterList(objectName, randomNumber);
        return starterText + randomNumber;
    }

    public void UpdateHideText()
    {
        if (storyModeActive)
        {
            return;
        }
        ShowDescription = !ShowDescription;
        print($"NEW SHOW DESCRIPTION = {_showDescription}");
    }

    private void AddToCounterList(string objectName, int newValue)
    {
        if (convertObjectName.ContainsKey(objectName))
        {
            objectName = convertObjectName[objectName];
        }
        if (!objectDescriptionCounter.ContainsKey(objectName)) return;

        if (!objectDescriptionCounter[objectName].Contains(newValue))
        {
            objectDescriptionCounter[objectName].Add(newValue);
        }
    }

    private void PrintDictionary()
    {
        if (objectDescriptionCounter == null || objectDescriptionCounter.Count == 0)
        {
            Debug.Log("objectDescriptionCounter is empty.");
            return;
        }

        var formattedEntries = objectDescriptionCounter.Select(kvp => 
            $"<b>{kvp.Key}</b>: [{string.Join(", ", kvp.Value)}]");

        Debug.Log($"<b>Object Description Counter:</b>\n{string.Join("\n", formattedEntries)}");
    }


    public Dictionary<String, int> GetObjectCounterMax()
    {
        return objectCounterMax;
    }

    public Dictionary<String, List<int>> GetObjectDescriptionCounter()
    {
        return objectDescriptionCounter;
    }
    // aaaa


     private void OnEnable()
    {
        DialogueManagerScript.StoryModeActive += UpdateClickableState;
    }

    private void OnDisable()
    {
        DialogueManagerScript.StoryModeActive -= UpdateClickableState;
    }

    private void UpdateClickableState(bool newState)
    {
        storyModeActive = newState;
        // if (storyModeActive)
        // {
        //     DeactivateEverything();
        //     EnigmaMachineInteractableControllerScript.Instance.DisableAllInteractable();
        // }
        // else
        // {
        //     ActivateEverything();
        //     EnigmaMachineInteractableControllerScript.Instance.EnableAllInteractable();
        // }
    }

}
