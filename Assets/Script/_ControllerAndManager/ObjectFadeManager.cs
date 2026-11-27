
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectFadeManager : MonoBehaviour
{
    private static ObjectFadeManager instance;

    private Dictionary<GameObject, Coroutine> activeFades = new Dictionary<GameObject, Coroutine>();
    private Dictionary<GameObject, Material[]> objectMaterials = new Dictionary<GameObject, Material[]>();
    private Dictionary<GameObject, float[]> originalAlphas = new Dictionary<GameObject, float[]>();

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private static void CreateManager()
    {
        if (instance != null) return;

        GameObject manager = new GameObject("ObjectFadeManager");
        instance = manager.AddComponent<ObjectFadeManager>();
    }

    public static void FadeObject(GameObject obj, float duration = 2f)
    {
        if (obj == null) return;

        CreateManager();
        instance.StartFade(obj, 0f, duration);
    }

    public static void FadeInObject(GameObject obj, float duration = 2f)
    {
        if (obj == null) return;

        CreateManager();
        instance.StartFade(obj, 1f, duration);
    }

    private bool ShouldExclude(Renderer rend, Transform root)
    {
        ExcludeFromFade marker = rend.GetComponentInParent<ExcludeFromFade>();
        
        if (marker == null) return false;
        
        // If it's directly on the renderer's GameObject, always exclude
        if (marker.gameObject == rend.gameObject) return true;
        
        // If it's on a parent, exclude only if includeChildren is enabled (and within the faded root)
        return marker.includeChildren && marker.transform.IsChildOf(root) || marker.transform == root;
    }

    private void StartFade(GameObject obj, float targetAlpha, float duration)
{
    // Stop any existing fade on this object
    if (activeFades.ContainsKey(obj))
    {
        StopCoroutine(activeFades[obj]);
        activeFades.Remove(obj);
    }

    // Get ALL materials across all renderers and remember original alpha values
    if (!objectMaterials.ContainsKey(obj))
    {
        // Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);
        List<Material> materialList = new List<Material>();

        foreach (Renderer rend in renderers)
        {
            // .materials (plural) instantiates and returns all material slots on this renderer
            Material[] rendMaterials = rend.materials;

            for (int i = 0; i < rendMaterials.Length; i++)
            {

                if (ShouldExclude(rend, obj.transform))
                {
                    continue;
                }
                Material mat = rendMaterials[i];

                // Configure URP/Lit for proper alpha transparency
                mat.SetFloat("_Surface", 1);
                mat.SetFloat("_Blend", 0);

                mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

                mat.SetFloat("_ZWrite", 0);

                mat.SetOverrideTag("RenderType", "Transparent");

                mat.renderQueue = 3000;

                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");

                materialList.Add(mat);
            }
        }

        Material[] materials = materialList.ToArray();
        float[] alphas = new float[materials.Length];

        for (int i = 0; i < materials.Length; i++)
        {
            // alphas[i] = materials[i].color.a;
            alphas[i] = materials[i].GetColor("_BaseColor").a;
        }

        objectMaterials[obj] = materials;
        originalAlphas[obj] = alphas;
    }

    activeFades[obj] = StartCoroutine(
        FadeCoroutine(obj, targetAlpha, duration)
    );
}

    private IEnumerator FadeCoroutine(GameObject obj, float targetAlpha, float duration)
    {
        Material[] materials = objectMaterials[obj];
        float[] alphas = originalAlphas[obj];

        float[] startingAlphas = new float[materials.Length];

        for (int i = 0; i < materials.Length; i++)
        {
            startingAlphas[i] = materials[i].color.a;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);

            for (int i = 0; i < materials.Length; i++)
            {
                Color colour = materials[i].GetColor("_BaseColor");

                float target = alphas[i] * targetAlpha;

                colour.a = Mathf.Lerp(startingAlphas[i], target, t);

                materials[i].SetColor("_BaseColor", colour);
            }

            yield return null;
        }

        // Set final alpha
        for (int i = 0; i < materials.Length; i++)
        {
            Color colour = materials[i].GetColor("_BaseColor");
            colour.a = alphas[i] * targetAlpha;
            materials[i].SetColor("_BaseColor", colour);
        }

        activeFades.Remove(obj);
    }
}
