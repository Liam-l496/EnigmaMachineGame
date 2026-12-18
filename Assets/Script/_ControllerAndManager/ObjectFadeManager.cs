
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class ObjectFadeManager : MonoBehaviour
// {
//     private static ObjectFadeManager instance;

//     private Dictionary<GameObject, Coroutine> activeFades = new Dictionary<GameObject, Coroutine>();
//     private Dictionary<GameObject, Material[]> objectMaterials = new Dictionary<GameObject, Material[]>();
//     private Dictionary<GameObject, float[]> originalAlphas = new Dictionary<GameObject, float[]>();

//     private void Awake()
//     {
//         instance = this;
//         DontDestroyOnLoad(gameObject);
//     }

//     private static void CreateManager()
//     {
//         if (instance != null) return;

//         GameObject manager = new GameObject("ObjectFadeManager");
//         instance = manager.AddComponent<ObjectFadeManager>();
//     }

//     public static void FadeObject(GameObject obj, float duration = 2f)
//     {
//         if (obj == null) return;

//         CreateManager();
//         instance.StartFade(obj, 0f, duration);
//     }

//     public static void FadeInObject(GameObject obj, float duration = 2f)
//     {
//         if (obj == null) return;

//         CreateManager();
//         instance.StartFade(obj, 1f, duration);
//     }

//     private bool ShouldExclude(Renderer rend, Transform root)
//     {
//         ExcludeFromFade marker = rend.GetComponentInParent<ExcludeFromFade>();
        
//         if (marker == null) return false;
        
//         // If it's directly on the renderer's GameObject, always exclude
//         if (marker.gameObject == rend.gameObject) return true;
        
//         // If it's on a parent, exclude only if includeChildren is enabled (and within the faded root)
//         return marker.includeChildren && marker.transform.IsChildOf(root) || marker.transform == root;
//     }

//     private void StartFade(GameObject obj, float targetAlpha, float duration)
//     {
//         // Stop any existing fade on this object
//         if (activeFades.ContainsKey(obj))
//         {
//             StopCoroutine(activeFades[obj]);
//             activeFades.Remove(obj);
//         }

//         // Get and cache materials only once
//         if (!objectMaterials.ContainsKey(obj))
//         {
//             Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);
//             List<Material> materialList = new List<Material>();

//             foreach (Renderer rend in renderers)
//             {
//                 if (ShouldExclude(rend, obj.transform))
//                     continue;

//                 Material[] rendMaterials = rend.materials;

//                 foreach (Material mat in rendMaterials)
//                 {
//                     materialList.Add(mat);
//                 }
//             }

//             Material[] materials = materialList.ToArray();
//             float[] alphas = new float[materials.Length];

//             for (int i = 0; i < materials.Length; i++)
//             {
//                 alphas[i] = materials[i].GetColor("_BaseColor").a;
//             }

//             objectMaterials[obj] = materials;
//             originalAlphas[obj] = alphas;
//         }

//         // ALWAYS restore transparent rendering before starting a fade
//         Material[] cachedMaterials = objectMaterials[obj];

//         foreach (Material mat in cachedMaterials)
//         {
//             SetMaterialTransparent(mat);
//         }

//         // Start the new fade
//         activeFades[obj] = StartCoroutine(
//             FadeCoroutine(obj, targetAlpha, duration)
//         );
//     }

    
//     private IEnumerator FadeCoroutine(GameObject obj, float targetAlpha, float duration)
//     {
//         Material[] materials = objectMaterials[obj];
//         float[] alphas = originalAlphas[obj];

//         float[] startingAlphas = new float[materials.Length];

//         for (int i = 0; i < materials.Length; i++)
//         {
//             startingAlphas[i] = materials[i].GetColor("_BaseColor").a;
//         }

//         float elapsed = 0f;

//         while (elapsed < duration)
//         {
//             elapsed += Time.deltaTime;

//             float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);

//             for (int i = 0; i < materials.Length; i++)
//             {
//                 Color colour = materials[i].GetColor("_BaseColor");

//                 float target = alphas[i] * targetAlpha;

//                 colour.a = Mathf.Lerp(startingAlphas[i], target, t);

//                 materials[i].SetColor("_BaseColor", colour);
//             }

//             yield return null;
//         }

//         // Set final alpha
//         for (int i = 0; i < materials.Length; i++)
//         {
//             Color colour = materials[i].GetColor("_BaseColor");
//             colour.a = alphas[i] * targetAlpha;
//             materials[i].SetColor("_BaseColor", colour);
//         }

//         // Only restore opaque rendering AFTER the fade-in has completed
//         if (targetAlpha >= 1f)
//         {
//             for (int i = 0; i < materials.Length; i++)
//             {
//                 SetMaterialOpaque(materials[i]);
//             }
//         }

//         activeFades.Remove(obj);
//     }


//     private void SetMaterialOpaque(Material mat)
//     {
//         // Restore URP/Lit opaque rendering
//         mat.SetFloat("_Surface", 0);
//         mat.SetFloat("_Blend", 0);

//         mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One);
//         mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.Zero);

//         mat.SetFloat("_ZWrite", 1);

//         mat.SetOverrideTag("RenderType", "Opaque");

//         mat.renderQueue = -1;

//         mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
//         mat.DisableKeyword("_ALPHATEST_ON");
//         mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
//     }

//     private void SetMaterialTransparent(Material mat)
//     {
//         mat.SetFloat("_Surface", 1);
//         mat.SetFloat("_Blend", 0);

//         mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
//         mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

//         mat.SetFloat("_ZWrite", 0);

//         mat.SetOverrideTag("RenderType", "Transparent");

//         mat.renderQueue = 3000;

//         mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
//         mat.DisableKeyword("_ALPHATEST_ON");
//         mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
//     }

// }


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

    public static void FadeObject(GameObject obj, float duration = 2f, bool deactivateObject = false)
    {
        if (obj == null) return;

        CreateManager();
        instance.StartFade(obj, 0f, duration, deactivateObject);
    }

    public static void FadeInObject(GameObject obj, float duration = 2f, bool deactivateObject = false)
    {
        if (obj == null) return;

        CreateManager();
        instance.StartFade(obj, 1f, duration, deactivateObject);
    }

    private bool ShouldExclude(Renderer rend, Transform root)
    {
        ExcludeFromFade marker = rend.GetComponentInParent<ExcludeFromFade>();
        
        if (marker == null) return false;
        
        // If it's directly on the renderer's GameObject, always exclude
        if (marker.gameObject == rend.gameObject) return true;
        
        // If it's on a parent, exclude only if includeChildren is enabled (and within the faded root)
        return (marker.includeChildren && marker.transform.IsChildOf(root)) || marker.transform == root;
    }

    private bool ShouldExcludeMaterial(Material mat)
    {
        if (mat == null) return true;

        // Exclude Quick Outline's injected runtime materials (OutlineMask / OutlineFill)
        if (mat.name.StartsWith("OutlineMask") || mat.name.StartsWith("OutlineFill"))
            return true;

        if (mat.shader != null && (mat.shader.name == "Custom/OutlineMask" || mat.shader.name == "Custom/OutlineFill"))
            return true;

        // Safety check: only cache materials that actually support URP _BaseColor
        if (!mat.HasProperty("_BaseColor"))
            return true;

        return false;
    }

    private void StartFade(GameObject obj, float targetAlpha, float duration, bool deactivateObject)
    {
        // Stop any existing fade on this object
        if (activeFades.ContainsKey(obj))
        {
            StopCoroutine(activeFades[obj]);
            activeFades.Remove(obj);
        }

        // Get and cache materials only once
        if (!objectMaterials.ContainsKey(obj))
        {
            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);
            List<Material> materialList = new List<Material>();

            foreach (Renderer rend in renderers)
            {
                if (ShouldExclude(rend, obj.transform))
                    continue;

                Material[] rendMaterials = rend.materials;

                foreach (Material mat in rendMaterials)
                {
                    if (ShouldExcludeMaterial(mat))
                        continue;

                    materialList.Add(mat);
                }
            }

            Material[] materials = materialList.ToArray();
            float[] alphas = new float[materials.Length];

            for (int i = 0; i < materials.Length; i++)
            {
                alphas[i] = materials[i].GetColor("_BaseColor").a;
            }

            objectMaterials[obj] = materials;
            originalAlphas[obj] = alphas;
        }

        // ALWAYS restore transparent rendering before starting a fade
        Material[] cachedMaterials = objectMaterials[obj];

        foreach (Material mat in cachedMaterials)
        {
            if (mat != null)
                SetMaterialTransparent(mat);
        }

        // Start the new fade
        activeFades[obj] = StartCoroutine(
            FadeCoroutine(obj, targetAlpha, duration, deactivateObject)
        );
    }

    private IEnumerator FadeCoroutine(GameObject obj, float targetAlpha, float duration, bool deactivateObject)
    {

        if (targetAlpha == 1f)
        {
            obj.SetActive(true);
        }
        Material[] materials = objectMaterials[obj];
        float[] alphas = originalAlphas[obj];

        float[] startingAlphas = new float[materials.Length];

        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] != null)
                startingAlphas[i] = materials[i].GetColor("_BaseColor").a;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);

            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == null) continue;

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
            if (materials[i] == null) continue;

            Color colour = materials[i].GetColor("_BaseColor");
            colour.a = alphas[i] * targetAlpha;
            materials[i].SetColor("_BaseColor", colour);
        }

        // Only restore opaque rendering AFTER the fade-in has completed
        if (targetAlpha >= 1f)
        {
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null)
                    SetMaterialOpaque(materials[i]);
            }
        }

        activeFades.Remove(obj);
        if (deactivateObject)
        {
            obj.SetActive(false);
        }
    }

    private void SetMaterialOpaque(Material mat)
    {
        // Restore URP/Lit opaque rendering
        mat.SetFloat("_Surface", 0);
        mat.SetFloat("_Blend", 0);

        mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One);
        mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.Zero);

        mat.SetFloat("_ZWrite", 1);

        mat.SetOverrideTag("RenderType", "Opaque");

        mat.renderQueue = -1;

        mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
    }

    private void SetMaterialTransparent(Material mat)
    {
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
    }
}