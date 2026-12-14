
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneDeclutterAnimator : MonoBehaviour
{
    [Header("List of Objects")]
    public List<GameObject> LiftUpForKeyPress;
    public List<GameObject> RowKeysTop;
    public List<GameObject> RowKeysMid;
    public List<GameObject> RowKeysBot;

    public List<GameObject> rotor2;
    public List<GameObject> rotor3;
    public List<GameObject> reflector;
    public List<GameObject> actuatorBarLight;

    [Header("Animation Settings")]
    [SerializeField] private float moveDistance = 10f;
    [SerializeField] private float animationDuration = 1.5f;
    [SerializeField] private float staggerDelay = 0.15f;

    [SerializeField] private AnimationCurve movementCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Options")]
    [SerializeField] private bool disableAfterAnimation = false;
    [SerializeField] private bool useLocalPosition = false;

    public bool CurrentlyInAnimation =>
        activeSequenceCount > 0 || activeAnimations.Count > 0;

    private readonly Dictionary<Transform, Vector3> originalPositions =
        new Dictionary<Transform, Vector3>();

    private class AnimationState
    {
        public Coroutine coroutine;
        public Vector3 targetPosition;
    }

    private readonly Dictionary<Transform, AnimationState> activeAnimations =
        new Dictionary<Transform, AnimationState>();

    private int activeSequenceCount;

    // --------------------------------------------------
    // PUBLIC FUNCTIONS
    // --------------------------------------------------

    public void AnimateUp(List<Transform> objects)
    {
        Animate(objects, true);
    }

    public void AnimateDown(List<Transform> objects)
    {
        Animate(objects, false);
    }

    public void AnimateUp(List<GameObject> objects)
    {
        if (objects == null)
            return;

        List<Transform> transforms = new List<Transform>();

        foreach (GameObject obj in objects)
        {
            if (obj != null)
                transforms.Add(obj.transform);
        }

        AnimateUp(transforms);
    }

    public void AnimateDown(List<GameObject> objects)
    {
        if (objects == null)
            return;

        List<Transform> transforms = new List<Transform>();

        for (int i = objects.Count - 1; i >= 0; i--)
        {
            if (objects[i] != null)
                transforms.Add(objects[i].transform);
        }

        AnimateDown(transforms);
    }

    public void AnimateUp(GameObject objects)
    {
        if (objects == null)
            return;

        List<Transform> transforms = new List<Transform>
        {
            objects.transform
        };


        AnimateUp(transforms);
    }

    public void AnimateDown(GameObject objects)
    {
        if (objects == null)
            return;

        List<Transform> transforms = new List<Transform>
        {
            objects.transform
        };

        AnimateDown(transforms);
    }

    // --------------------------------------------------
    // FIND OBJECTS THAT CAN BE ANIMATED
    // --------------------------------------------------

    private List<Transform> GetAnimatableObjects(
        List<Transform> objects)
    {
        List<Transform> result = new List<Transform>();
        HashSet<Transform> addedObjects = new HashSet<Transform>();

        foreach (Transform obj in objects)
        {
            if (obj == null)
                continue;

            CollectAnimatableObjects(obj, result, addedObjects);
        }

        return result;
    }

    private void CollectAnimatableObjects(
        Transform obj,
        List<Transform> result,
        HashSet<Transform> addedObjects)
    {
        if (obj == null)
            return;

        if (IgnoreSceneDeclutter.ShouldIgnore(obj))
            return;

        if (!ContainsIgnoredDescendant(obj))
        {
            if (addedObjects.Add(obj))
                result.Add(obj);

            return;
        }

        foreach (Transform child in obj)
        {
            CollectAnimatableObjects(child, result, addedObjects);
        }
    }

    private bool ContainsIgnoredDescendant(Transform obj)
    {
        foreach (Transform child in obj)
        {
            if (IgnoreSceneDeclutter.ShouldIgnore(child))
                return true;

            if (ContainsIgnoredDescendant(child))
                return true;
        }

        return false;
    }

    // --------------------------------------------------
    // ANIMATION MANAGEMENT
    // --------------------------------------------------

    private void Animate(List<Transform> objects, bool moveUp)
    {
        if (objects == null || objects.Count == 0)
            return;

        List<Transform> animatableObjects =
            GetAnimatableObjects(objects);

        if (animatableObjects.Count == 0)
            return;

        StartCoroutine(AnimateSequence(animatableObjects, moveUp));
    }

    // private IEnumerator AnimateSequence(
    //     List<Transform> objects,
    //     bool moveUp)
    // {
    //     activeSequenceCount++;

    //     foreach (Transform obj in objects)
    //     {
    //         if (obj == null)
    //             continue;

    //         if (!originalPositions.ContainsKey(obj))
    //         {
    //             originalPositions[obj] = useLocalPosition
    //                 ? obj.localPosition
    //                 : obj.position;
    //         }

    //         if (moveUp && !obj.gameObject.activeSelf)
    //             obj.gameObject.SetActive(true);

    //         Vector3 originalPosition = originalPositions[obj];

    //         Vector3 targetPosition = moveUp
    //             ? originalPosition + Vector3.up * moveDistance
    //             : originalPosition;
    private IEnumerator AnimateSequence(
        List<Transform> objects,
        bool moveUp)
    {
        activeSequenceCount++;

        foreach (Transform obj in objects)
        {
            if (obj == null)
                continue;

            if (!originalPositions.ContainsKey(obj))
            {
                Vector3 current = useLocalPosition
                    ? obj.localPosition
                    : obj.position;

                originalPositions[obj] = moveUp
                    ? current
                    : current - Vector3.up * moveDistance;
            }

            if (!obj.gameObject.activeSelf)
                obj.gameObject.SetActive(true);

            Vector3 originalPosition = originalPositions[obj];

            Vector3 targetPosition = moveUp
                ? originalPosition + Vector3.up * moveDistance
                : originalPosition;


            // Check whether this object is already animating.
            if (activeAnimations.TryGetValue(
                obj, out AnimationState currentState))
            {
                // Already moving towards this destination.
                // Leave the existing animation running.
                if (Vector3.Distance(
                    currentState.targetPosition,
                    targetPosition) < 0.001f)
                {
                    // Do nothing. Existing animation continues.
                }
                else
                {
                    // A different destination was requested.
                    // Restart from the current position.
                    if (currentState.coroutine != null)
                        StopCoroutine(currentState.coroutine);

                    activeAnimations.Remove(obj);

                    StartObjectAnimation(obj, targetPosition);
                }
            }
            else
            {
                StartObjectAnimation(obj, targetPosition);
            }

            if (staggerDelay > 0f)
                yield return new WaitForSeconds(staggerDelay);
        }

        activeSequenceCount--;
    }

    // --------------------------------------------------
    // INDIVIDUAL OBJECT ANIMATION
    // --------------------------------------------------

    private void StartObjectAnimation(
        Transform obj,
        Vector3 targetPosition)
    {
        if (obj == null)
            return;

        Vector3 currentPosition = useLocalPosition
            ? obj.localPosition
            : obj.position;

        AnimationState state = new AnimationState
        {
            targetPosition = targetPosition
        };

        activeAnimations[obj] = state;

        state.coroutine = StartCoroutine(
            AnimateSingleObject(obj, currentPosition, state)
        );
    }

    private IEnumerator AnimateSingleObject(
        Transform obj,
        Vector3 startPosition,
        AnimationState state)
    {
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            if (obj == null)
                yield break;

            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / Mathf.Max(animationDuration, 0.001f)
            );

            float curveValue = movementCurve.Evaluate(t);

            Vector3 position = Vector3.LerpUnclamped(
                startPosition,
                state.targetPosition,
                curveValue
            );

            if (useLocalPosition)
                obj.localPosition = position;
            else
                obj.position = position;

            yield return null;
        }

        if (obj != null)
        {
            if (useLocalPosition)
                obj.localPosition = state.targetPosition;
            else
                obj.position = state.targetPosition;

            // Only disable when the final destination is upwards.
            Vector3 originalPosition = originalPositions[obj];

            bool movedUp = Vector3.Distance(
                state.targetPosition,
                originalPosition + Vector3.up * moveDistance
            ) < 0.001f;

            if (movedUp && disableAfterAnimation)
                obj.gameObject.SetActive(false);
        }

        // Only remove this animation if it is still the
        // currently registered animation for this object.
        if (obj != null &&
            activeAnimations.TryGetValue(obj, out AnimationState currentState) &&
            currentState == state)
        {
            activeAnimations.Remove(obj);
        }
    }
}
