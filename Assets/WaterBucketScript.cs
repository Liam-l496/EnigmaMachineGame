using System.Collections;
using UnityEngine;

public class WaterBucketScript : MonoBehaviour
{
    [Header("Child Water Reference")]
    [Tooltip("Drag the child water object here. If left empty, the script will search child objects automatically.")]
    public Renderer waterRenderer;

    [Header("Initial Water Colors")]
    public Color initialDeepColor = new Color(0.05f, 0.25f, 0.45f, 1f);
    public Color initialShallowColor = new Color(0.20f, 0.65f, 0.75f, 1f);

    [Header("New Water Colors")]
    public Color newDeepColor = new Color(0.15f, 0.45f, 0.20f, 1f);
    public Color newShallowColor = new Color(0.45f, 0.75f, 0.30f, 1f);

    [Header("Transition Settings")]
    public float transitionDuration = 3f;

    [Header("Shader Property IDs")]
    public string deepColorProperty = "Color_36218622185947c6a5ae36366d8e21d8";
    public string shallowColorProperty = "Color_93e06cd551a5449091bcde90b46765a0";

    private Material waterMaterial;
    private int deepColorID;
    private int shallowColorID;
    private Coroutine activeTransition;

    private void Awake()
    {
        deepColorID = Shader.PropertyToID(deepColorProperty);
        shallowColorID = Shader.PropertyToID(shallowColorProperty);

        // If not manually assigned in the Inspector, find the child Renderer using the water shader
        if (waterRenderer == null)
        {
            foreach (Renderer childRenderer in GetComponentsInChildren<Renderer>(true))
            {
                if (childRenderer.gameObject != gameObject &&
                    childRenderer.sharedMaterial != null &&
                    childRenderer.sharedMaterial.HasProperty(deepColorID))
                {
                    waterRenderer = childRenderer;
                    break;
                }
            }
        }

        if (waterRenderer != null)
        {
            // Accessing .material creates a runtime instance for this bucket only
            waterMaterial = waterRenderer.material;
            ApplyColorsImmediate(initialDeepColor, initialShallowColor);
        }
        else
        {
            Debug.LogWarning($"[{nameof(WaterBucketScript)}] Could not find a child Renderer with the water material on {gameObject.name}.", this);
        }
    }

    /// <summary>
    /// Smoothly transitions the water to the New Deep/Shallow Colors set in the Inspector.
    /// </summary>
    public void TransitionToNewColor()
    {
        TransitionToColor(newDeepColor, newShallowColor, transitionDuration);
    }

    /// <summary>
    /// Smoothly transitions the water to custom target colors over a given duration.
    /// </summary>
    public void TransitionToColor(Color targetDeep, Color targetShallow, float duration = -1f)
    {
        if (waterMaterial == null) return;
        if (duration < 0f) duration = transitionDuration;

        if (activeTransition != null)
            StopCoroutine(activeTransition);

        activeTransition = StartCoroutine(LerpColorsRoutine(targetDeep, targetShallow, duration));
    }

    /// <summary>
    /// Smoothly transitions the water back to its initial colors.
    /// </summary>
    public void ResetToInitialColor(float duration = -1f)
    {
        TransitionToColor(initialDeepColor, initialShallowColor, duration);
    }

    private void ApplyColorsImmediate(Color deep, Color shallow)
    {
        if (waterMaterial.HasProperty(deepColorID))
            waterMaterial.SetColor(deepColorID, deep);

        if (waterMaterial.HasProperty(shallowColorID))
            waterMaterial.SetColor(shallowColorID, shallow);
    }

    private IEnumerator LerpColorsRoutine(Color targetDeep, Color targetShallow, float duration)
    {
        Color startDeep = waterMaterial.HasProperty(deepColorID) ? waterMaterial.GetColor(deepColorID) : initialDeepColor;
        Color startShallow = waterMaterial.HasProperty(shallowColorID) ? waterMaterial.GetColor(shallowColorID) : initialShallowColor;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            ApplyColorsImmediate(
                Color.Lerp(startDeep, targetDeep, t),
                Color.Lerp(startShallow, targetShallow, t)
            );

            yield return null;
        }

        ApplyColorsImmediate(targetDeep, targetShallow);
        activeTransition = null;
    }
}