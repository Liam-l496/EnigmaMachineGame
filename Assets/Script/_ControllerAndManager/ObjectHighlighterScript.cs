using UnityEngine;

public static class OutlineManager
{
    public enum OutlineState
    {
        None,       // No outline managed by OutlineManager (or restored to disabled)
        FadingIn,   // Actively transitioning toward a target color/width
        Solid,      // Finished fading in and holding steady
        Pulsing,    // Actively oscillating
        FadingOut   // Actively transitioning out before removal/restoration
    }

    private class OutlineFader : MonoBehaviour
    {
        public bool wasAddedByHighlight;
        public bool originalEnabled;
        public Color originalColor;
        public float originalWidth;
        public Outline.Mode originalMode;

        public OutlineState CurrentState { get; private set; } = OutlineState.None;

        private Outline outline;

        private Color startColor;
        private float startWidth;
        private Color targetColor;
        private float targetWidth;

        private float duration;
        private float elapsed;

        // Pulsing variables
        private float pulseSpeed;
        private float pulseTimer;
        private Color pulseColor;
        private float pulseWidth;

        public void Initialize(
            Outline targetOutline,
            bool addedByHighlight,
            bool origEnabled,
            Color origColor,
            float origWidth,
            Outline.Mode origMode)
        {
            outline = targetOutline;
            wasAddedByHighlight = addedByHighlight;
            originalEnabled = origEnabled;
            originalColor = origColor;
            originalWidth = origWidth;
            originalMode = origMode;
        }

        public void FadeTo(
            Color endColor,
            float endWidth,
            Outline.Mode mode,
            float fadeDuration)
        {
            if (outline == null) return;

            bool isCurrentlyFadingIn = CurrentState == OutlineState.FadingIn;

            outline.enabled = true;
            outline.OutlineMode = mode;

            startColor = (wasAddedByHighlight && !isCurrentlyFadingIn)
                ? new Color(endColor.r, endColor.g, endColor.b, 0f)
                : outline.OutlineColor;

            startWidth = (wasAddedByHighlight && !isCurrentlyFadingIn)
                ? 0f
                : outline.OutlineWidth;

            targetColor = endColor;
            targetWidth = endWidth;
            duration = fadeDuration;
            elapsed = 0f;

            if (duration <= 0f)
            {
                outline.OutlineColor = targetColor;
                outline.OutlineWidth = targetWidth;
                CurrentState = OutlineState.Solid;
            }
            else
            {
                outline.OutlineColor = startColor;
                outline.OutlineWidth = startWidth;
                CurrentState = OutlineState.FadingIn;
            }
        }

        public void StartPulse(
            Color color,
            float width,
            Outline.Mode mode,
            float speed)
        {
            if (outline == null) return;

            outline.enabled = true;
            outline.OutlineMode = mode;

            pulseColor = color;
            pulseWidth = width;
            pulseSpeed = Mathf.Max(0.01f, speed);
            pulseTimer = 0f;

            CurrentState = OutlineState.Pulsing;

            // Start with an invisible outline
            outline.OutlineColor = new Color(
                color.r, color.g, color.b, 0f);

            outline.OutlineWidth = 0f;
        }

        public void StopPulse()
        {
            if (CurrentState != OutlineState.Pulsing) return;

            if (outline == null)
            {
                CurrentState = OutlineState.None;
                return;
            }

            if (!wasAddedByHighlight)
            {
                // Restore the original outline
                outline.OutlineColor = originalColor;
                outline.OutlineWidth = originalWidth;
                outline.OutlineMode = originalMode;
                outline.enabled = originalEnabled;

                CurrentState = originalEnabled ? OutlineState.Solid : OutlineState.None;
            }
            else
            {
                // No original outline existed, so leave a solid version
                // of the pulsing outline instead.
                outline.OutlineColor = pulseColor;
                outline.OutlineWidth = pulseWidth;

                CurrentState = OutlineState.Solid;
            }
        }

        public void FadeOutAndRemove(float fadeDuration)
        {
            if (outline == null)
            {
                CurrentState = OutlineState.None;
                Destroy(this);
                return;
            }

            startColor = outline.OutlineColor;
            startWidth = outline.OutlineWidth;

            if (wasAddedByHighlight)
            {
                targetColor = new Color(
                    startColor.r, startColor.g, startColor.b, 0f);

                targetWidth = 0f;
            }
            else
            {
                targetColor = originalEnabled
                    ? originalColor
                    : new Color(startColor.r, startColor.g, startColor.b, 0f);

                targetWidth = originalEnabled ? originalWidth : 0f;
            }

            duration = fadeDuration;
            elapsed = 0f;
            CurrentState = OutlineState.FadingOut;

            if (duration <= 0f)
            {
                FinishRemoval();
            }
        }

        private void Update()
        {
            if (outline == null)
            {
                CurrentState = OutlineState.None;
                return;
            }

            // Handle pulsing
            if (CurrentState == OutlineState.Pulsing)
            {
                pulseTimer += Time.deltaTime;

                // Oscillates smoothly between 0 and 1
                float t = (Mathf.Sin(
                    pulseTimer * pulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;

                outline.OutlineColor = new Color(
                    pulseColor.r,
                    pulseColor.g,
                    pulseColor.b,
                    pulseColor.a * t);

                outline.OutlineWidth = pulseWidth * t;

                return;
            }

            // Handle normal fading (FadingIn or FadingOut)
            if (CurrentState != OutlineState.FadingIn &&
                CurrentState != OutlineState.FadingOut)
            {
                return;
            }

            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            float smoothT = Mathf.SmoothStep(0f, 1f, progress);

            outline.OutlineColor = Color.Lerp(
                startColor, targetColor, smoothT);

            outline.OutlineWidth = Mathf.Lerp(
                startWidth, targetWidth, smoothT);

            if (progress >= 1f)
            {
                if (CurrentState == OutlineState.FadingOut)
                {
                    FinishRemoval();
                }
                else
                {
                    CurrentState = OutlineState.Solid;
                }
            }
        }

        private void FinishRemoval()
        {
            if (outline != null)
            {
                if (wasAddedByHighlight)
                {
                    Destroy(outline);
                }
                else
                {
                    outline.OutlineColor = originalColor;
                    outline.OutlineWidth = originalWidth;
                    outline.OutlineMode = originalMode;
                    outline.enabled = originalEnabled;
                }
            }

            CurrentState = OutlineState.None;
            Destroy(this);
        }
    }

    // Query the current outline state of any GameObject from another script
    public static OutlineState GetOutlineState(GameObject target)
    {
        if (target != null &&
            target.TryGetComponent<OutlineFader>(out OutlineFader fader))
        {
            return fader.CurrentState;
        }

        return OutlineState.None;
    }

    public static Outline SetOutline(
        GameObject target,
        Color color,
        float width = 5f,
        float fadeDuration = 0.35f,
        Outline.Mode mode = Outline.Mode.OutlineAll)
    {
        if (target == null) return null;

        OutlineFader fader = GetOrCreateFader(target, mode, out Outline outline);
        fader.FadeTo(color, width, mode, fadeDuration);

        return outline;
    }

    // Start a continuously pulsing outline
    public static Outline PulseOutline(
        GameObject target,
        Color color,
        float width = 5f,
        float pulseSpeed = 1f,
        Outline.Mode mode = Outline.Mode.OutlineAll)
    {
        if (target == null) return null;

        OutlineFader fader = GetOrCreateFader(target, mode, out Outline outline);
        fader.StartPulse(color, width, mode, pulseSpeed);

        return outline;
    }

    // Stop pulsing without removing the outline
    public static void StopPulseOutline(GameObject target)
    {
        if (target == null) return;

        if (target.TryGetComponent<OutlineFader>(
            out OutlineFader fader))
        {
            fader.StopPulse();
        }
    }

    public static void RemoveOutline(
        GameObject target,
        float fadeDuration = 0.35f)
    {
        if (target == null) return;

        if (target.TryGetComponent<OutlineFader>(
            out OutlineFader fader))
        {
            fader.FadeOutAndRemove(fadeDuration);
        }
    }

    private static OutlineFader GetOrCreateFader(
        GameObject target,
        Outline.Mode defaultMode,
        out Outline outline)
    {
        bool isNewFader = false;

        if (!target.TryGetComponent<OutlineFader>(out OutlineFader fader))
        {
            fader = target.AddComponent<OutlineFader>();
            fader.hideFlags = HideFlags.HideInInspector;
            isNewFader = true;
        }

        bool hasExistingOutline = target.TryGetComponent<Outline>(out outline);

        if (isNewFader)
        {
            if (hasExistingOutline)
            {
                fader.Initialize(
                    outline,
                    false,
                    outline.enabled,
                    outline.OutlineColor,
                    outline.OutlineWidth,
                    outline.OutlineMode
                );
            }
            else
            {
                outline = target.AddComponent<Outline>();

                fader.Initialize(
                    outline,
                    true,
                    false,
                    Color.clear,
                    0f,
                    defaultMode
                );
            }
        }

        return fader;
    }
}