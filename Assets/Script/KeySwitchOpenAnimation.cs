
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeySwitchOpenAnimation : MonoBehaviour
{
    public bool StartAnimation = false;
    private bool previousState = false;

    [Header("Key Conductors")]
    [SerializeField] GameObject WholeObject;
    [SerializeField] GameObject ConductorTop;
    [SerializeField] GameObject ConductorMid;
    [SerializeField] GameObject ConductorBot;

    [Header("Animation Settings")]
    [SerializeField] float LiftAmount = 0.05f;
    [SerializeField] float SeparationAmount = 0.05f;
    [SerializeField] float LiftDuration = 0.3f;
    [SerializeField] float SeparationDuration = 0.4f;

    [Header("Highlighting Colour")]
    public Color topHighlightColour = Color.green;
    public Color midHighlightColour = Color.cyan;
    public Color botHighlightColour = Color.green;


    private Vector3 wholeOriginalPosition;
    private Vector3 topOriginalPosition;
    private Vector3 midOriginalPosition;
    private Vector3 botOriginalPosition;

    private Coroutine activeAnimation;

    private void Awake()
    {
        // Store original local positions
        wholeOriginalPosition = WholeObject.transform.localPosition;
        topOriginalPosition = ConductorTop.transform.localPosition;
        midOriginalPosition = ConductorMid.transform.localPosition;
        botOriginalPosition = ConductorBot.transform.localPosition;
    }

    void Update()
    {
        if (StartAnimation == previousState) return;
        if (StartAnimation)
        {
            OpenKeySwitch();
        }
        else
        {
            CloseKeySwitch();
        }
        previousState = StartAnimation;
    }

    public void ColourKeySwitchTop(bool activate=true, bool pulse=true)
    {
        if (!activate)
        {
            OutlineManager.RemoveOutline(ConductorTop);
        }
        else if (pulse)
        {
            OutlineManager.PulseOutline(ConductorTop, topHighlightColour);
        }
        else if (!pulse)
        {
            OutlineManager.SetOutline(ConductorTop, topHighlightColour);            
        }
    }
        public void ColourKeySwitchMid(bool activate=true, bool pulse=true)
    {
        if (!activate)
        {
            OutlineManager.RemoveOutline(ConductorMid);
        }
        else if (pulse)
        {
            OutlineManager.PulseOutline(ConductorMid, midHighlightColour);
        }
        else if (!pulse)
        {
            OutlineManager.SetOutline(ConductorMid, midHighlightColour);            
        }
    }
        public void ColourKeySwitchBot(bool activate=true, bool pulse=true)
    {
        if (!activate)
        {
            OutlineManager.RemoveOutline(ConductorBot);
        }
        else if (pulse)
        {
            OutlineManager.PulseOutline(ConductorBot, botHighlightColour);
        }
        else if (!pulse)
        {
            OutlineManager.SetOutline(ConductorBot, botHighlightColour);            
        }
    }


    public void OpenKeySwitch()
    {
        if (activeAnimation != null)
            StopCoroutine(activeAnimation);

        activeAnimation = StartCoroutine(OpenAnimation());
    }

    public void CloseKeySwitch()
    {
        if (activeAnimation != null)
            StopCoroutine(activeAnimation);

        activeAnimation = StartCoroutine(CloseAnimation());
    }

    private IEnumerator OpenAnimation()
    {
        // Stage 1: Raise the entire object
        yield return MoveObject(
            WholeObject.transform,
            wholeOriginalPosition + Vector3.up * LiftAmount,
            LiftDuration
        );

        // Stage 2: Separate the conductors
        Coroutine top = StartCoroutine(MoveObject(
            ConductorTop.transform,
            topOriginalPosition + Vector3.up * SeparationAmount,
            SeparationDuration
        ));

        Coroutine bot = StartCoroutine(MoveObject(
            ConductorBot.transform,
            botOriginalPosition + Vector3.down * SeparationAmount,
            SeparationDuration
        ));

        yield return top;
        yield return bot;

        activeAnimation = null;
    }

    private IEnumerator CloseAnimation()
    {
        // Stage 1: Bring the conductors back together
        Coroutine top = StartCoroutine(MoveObject(
            ConductorTop.transform,
            topOriginalPosition,
            SeparationDuration
        ));

        Coroutine bot = StartCoroutine(MoveObject(
            ConductorBot.transform,
            botOriginalPosition,
            SeparationDuration
        ));

        yield return top;
        yield return bot;

        // Stage 2: Lower the entire object
        yield return MoveObject(
            WholeObject.transform,
            wholeOriginalPosition,
            LiftDuration
        );

        activeAnimation = null;
    }

    private IEnumerator MoveObject(
        Transform target,
        Vector3 targetPosition,
        float duration)
    {
        Vector3 startPosition = target.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            // Smooth easing
            t = Mathf.SmoothStep(0f, 1f, t);

            target.localPosition = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        target.localPosition = targetPosition;
    }
}
