// using UnityEngine;

// public static class OutlineHelper
// {
//     // Hidden component attached temporarily to remember the original outline state
//     private class OutlineBackup : MonoBehaviour
//     {
//         public bool wasAddedByHighlight;
//         public bool originalEnabled;
//         public Color originalColor;
//         public float originalWidth;
//         public Outline.Mode originalMode;
//     }

//     public static Outline SetOutline(GameObject target, Color color, float width = 5f, Outline.Mode mode = Outline.Mode.OutlineAll)
//     {
//         if (target == null) return null;

//         // Check if we already have an active highlight backup on this object
//         if (!target.TryGetComponent<OutlineBackup>(out OutlineBackup backup))
//         {
//             backup = target.AddComponent<OutlineBackup>();
//             backup.hideFlags = HideFlags.HideInInspector;

//             // Check if an Outline already existed on the object
//             if (target.TryGetComponent<Outline>(out Outline existingOutline))
//             {
//                 backup.wasAddedByHighlight = false;
//                 backup.originalEnabled = existingOutline.enabled;
//                 backup.originalColor = existingOutline.OutlineColor;
//                 backup.originalWidth = existingOutline.OutlineWidth;
//                 backup.originalMode = existingOutline.OutlineMode;
//             }
//             else
//             {
//                 backup.wasAddedByHighlight = true;
//             }
//         }

//         // Get or add the Outline component and apply highlight settings
//         if (!target.TryGetComponent<Outline>(out Outline outline))
//         {
//             outline = target.AddComponent<Outline>();
//         }

//         outline.enabled = true;
//         outline.OutlineColor = color;
//         outline.OutlineWidth = width;
//         outline.OutlineMode = mode;

//         return outline;
//     }

//     public static void RemoveOutline(GameObject target)
//     {
//         if (target == null) return;

//         // Only modify or delete if this object was highlighted by SetOutline()
//         if (target.TryGetComponent<OutlineBackup>(out OutlineBackup backup))
//         {
//             if (target.TryGetComponent<Outline>(out Outline outline))
//             {
//                 if (backup.wasAddedByHighlight)
//                 {
//                     // No outline existed before, so destroy the temporary one
//                     Object.Destroy(outline);
//                 }
//                 else
//                 {
//                     // Restore the pre-existing outline's exact settings
//                     outline.OutlineColor = backup.originalColor;
//                     outline.OutlineWidth = backup.originalWidth;
//                     outline.OutlineMode = backup.originalMode;
//                     outline.enabled = backup.originalEnabled;
//                 }
//             }

//             // Clean up the backup tracker
//             Object.Destroy(backup);
//         }
//     }
// }

using UnityEngine;

public static class OutlineManager
{
    private class OutlineFader : MonoBehaviour
    {
        public bool wasAddedByHighlight;
        public bool originalEnabled;
        public Color originalColor;
        public float originalWidth;
        public Outline.Mode originalMode;

        private Outline outline;
        private Color startColor;
        private float startWidth;
        private Color targetColor;
        private float targetWidth;

        private float duration;
        private float elapsed;
        private bool isFading;
        private bool isRemoving;

        public void Initialize(Outline targetOutline, bool addedByHighlight, bool origEnabled, Color origColor, float origWidth, Outline.Mode origMode)
        {
            outline = targetOutline;
            wasAddedByHighlight = addedByHighlight;
            originalEnabled = origEnabled;
            originalColor = origColor;
            originalWidth = origWidth;
            originalMode = origMode;
        }

        public void FadeTo(Color endColor, float endWidth, Outline.Mode mode, float fadeDuration)
        {
            if (outline == null) return;

            outline.enabled = true;
            outline.OutlineMode = mode;

            // Start from 0 if this outline was just created; otherwise blend from current state
            startColor = (wasAddedByHighlight && !isFading)
                ? new Color(endColor.r, endColor.g, endColor.b, 0f)
                : outline.OutlineColor;
            startWidth = (wasAddedByHighlight && !isFading) ? 0f : outline.OutlineWidth;

            targetColor = endColor;
            targetWidth = endWidth;
            duration = fadeDuration;
            elapsed = 0f;
            isRemoving = false;
            isFading = true;

            if (duration <= 0f)
            {
                outline.OutlineColor = targetColor;
                outline.OutlineWidth = targetWidth;
                isFading = false;
            }
            else
            {
                outline.OutlineColor = startColor;
                outline.OutlineWidth = startWidth;
            }
        }

        public void FadeOutAndRemove(float fadeDuration)
        {
            if (outline == null)
            {
                Destroy(this);
                return;
            }

            startColor = outline.OutlineColor;
            startWidth = outline.OutlineWidth;

            if (wasAddedByHighlight)
            {
                targetColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
                targetWidth = 0f;
            }
            else
            {
                targetColor = originalEnabled ? originalColor : new Color(startColor.r, startColor.g, startColor.b, 0f);
                targetWidth = originalEnabled ? originalWidth : 0f;
            }

            duration = fadeDuration;
            elapsed = 0f;
            isRemoving = true;
            isFading = true;

            if (duration <= 0f)
            {
                FinishRemoval();
            }
        }

        private void Update()
        {
            if (!isFading || outline == null) return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // SmoothStep eases in and out cleanly instead of moving linearly
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            outline.OutlineColor = Color.Lerp(startColor, targetColor, smoothT);
            outline.OutlineWidth = Mathf.Lerp(startWidth, targetWidth, smoothT);

            if (t >= 1f)
            {
                isFading = false;

                if (isRemoving)
                {
                    FinishRemoval();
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

            Destroy(this);
        }
    }

    public static Outline SetOutline(
        GameObject target,
        Color color,
        float width = 5f,
        float fadeDuration = 0.35f,
        Outline.Mode mode = Outline.Mode.OutlineAll)
    {
        if (target == null) return null;

        bool isNewFader = false;

        if (!target.TryGetComponent<OutlineFader>(out OutlineFader fader))
        {
            fader = target.AddComponent<OutlineFader>();
            fader.hideFlags = HideFlags.HideInInspector;
            isNewFader = true;
        }

        bool hasExistingOutline = target.TryGetComponent<Outline>(out Outline outline);

        if (isNewFader)
        {
            if (hasExistingOutline)
            {
                fader.Initialize(
                    outline,
                    addedByHighlight: false,
                    origEnabled: outline.enabled,
                    origColor: outline.OutlineColor,
                    origWidth: outline.OutlineWidth,
                    origMode: outline.OutlineMode
                );
            }
            else
            {
                outline = target.AddComponent<Outline>();
                fader.Initialize(
                    outline,
                    addedByHighlight: true,
                    origEnabled: false,
                    origColor: Color.clear,
                    origWidth: 0f,
                    origMode: mode
                );
            }
        }

        fader.FadeTo(color, width, mode, fadeDuration);
        return outline;
    }

    public static void RemoveOutline(GameObject target, float fadeDuration = 0.35f)
    {
        if (target == null) return;

        if (target.TryGetComponent<OutlineFader>(out OutlineFader fader))
        {
            fader.FadeOutAndRemove(fadeDuration);
        }
    }
}