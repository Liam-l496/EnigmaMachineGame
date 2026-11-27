using UnityEngine;

public class ExcludeFromFade : MonoBehaviour
{
    [Tooltip("If true, all child objects under this object will also be excluded from fading.")]
    public bool includeChildren = true;
}