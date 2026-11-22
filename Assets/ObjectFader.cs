using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectFader : MonoBehaviour
{
    private static ObjectFader _instance;
    private readonly Dictionary<GameObject, Coroutine> _activeFades = new();

    // Auto-creates a persistent manager in the scene on first use
    private static ObjectFader Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject manager = new GameObject("[ObjectFader]");
                _instance = manager.AddComponent<ObjectFader>();
                DontDestroyOnLoad(manager);
            }
            return _instance;
        }
    }

    /// <summary>
    /// Gradually fades an object (and all its child renderers) to invisible.
    /// </summary>
    public static void FadeOut(GameObject target, float duration = 1f, bool deactivateOnComplete = false)
    {
        if (target == null) return;
        Instance.StartFade(target, targetAlpha: 0f, duration, deactivateOnComplete);
    }

    /// <summary>
    /// Gradually fades an object (and all its child renderers) back to fully visible.
    /// </summary>
    public static void FadeIn(GameObject target, float duration = 1f)
    {
        if (target == null) return;
        Instance.StartFade(target, targetAlpha: 1f, duration, deactivateOnComplete: false);
    }

    private void StartFade(GameObject target, float targetAlpha, float duration, bool deactivateOnComplete)
    {
        bool wasAlreadyFading = _activeFades.TryGetValue(target, out Coroutine runningCoroutine);

        // Stop any active fade on this object so FadeIn and FadeOut never fight each other
        if (wasAlreadyFading && runningCoroutine != null)
        {
            StopCoroutine(runningCoroutine);
        }

        // If fading in a disabled or brand-new object, enable it and start from 0 alpha
        if (targetAlpha > 0f)
        {
            if (!target.activeSelf)
            {
                target.SetActive(true);
                wasAlreadyFading = false;
            }

            if (!wasAlreadyFading)
            {
                SetAlphaImmediate(target, 0f);
            }
        }

        _activeFades[target] = StartCoroutine(FadeRoutine(target, targetAlpha, duration, deactivateOnComplete));
    }

    private IEnumerator FadeRoutine(GameObject target, float targetAlpha, float duration, bool deactivateOnComplete)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
        List<Material> materials = new();
        List<float> startAlphas = new();

        foreach (Renderer r in renderers)
        {
            foreach (Material mat in r.materials)
            {
                materials.Add(mat);
                startAlphas.Add(mat.color.a);
            }
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Exit safely if the object gets destroyed mid-fade
            if (target == null) yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            for (int i = 0; i < materials.Count; i++)
            {
                Color c = materials[i].color;
                c.a = Mathf.Lerp(startAlphas[i], targetAlpha, t);
                materials[i].color = c;
            }

            yield return null;
        }

        if (target != null)
        {
            SetAlphaImmediate(target, targetAlpha);

            if (deactivateOnComplete && Mathf.Approximately(targetAlpha, 0f))
            {
                target.SetActive(false);
            }

            _activeFades.Remove(target);
        }
    }

    private static void SetAlphaImmediate(GameObject target, float alpha)
    {
        foreach (Renderer r in target.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material mat in r.materials)
            {
                Color c = mat.color;
                c.a = alpha;
                mat.color = c;
            }
        }
    }
}

// Optional extension methods so you can call target.FadeOut() directly on any GameObject
public static class GameObjectFadeExtensions
{
    public static void FadeOut(this GameObject target, float duration = 1f, bool deactivateOnComplete = false)
        => ObjectFader.FadeOut(target, duration, deactivateOnComplete);

    public static void FadeIn(this GameObject target, float duration = 1f)
        => ObjectFader.FadeIn(target, duration);
}