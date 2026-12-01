
using UnityEngine;

public class IgnoreSceneDeclutter : MonoBehaviour
{
    
    public static bool ShouldIgnore(Transform obj)
    {
        if (obj == null)
            return false;

        // Check this object and all its parents.
        return obj.GetComponentInParent<IgnoreSceneDeclutter>() != null;
    }
}