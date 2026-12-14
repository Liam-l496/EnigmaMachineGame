using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
public class KeySheetScript : MonoBehaviour
{
    // =========================================================
    // EXISTING GAME REFERENCES
    // =========================================================

    [Header("Game References")]
    public GameObject WritingQuad;
    public GameObject SettingsToday;
    public GameObject WaterBucket;
    public Transform WaterBucketDestination;
    public Quaternion WaterBucketRotation;
    public KeySheetManager keySheetManager;

    private Interactable interactable;
    public Rigidbody keySheetRigidBody;
    public ConstantForce keySheetConstantForce;

    private bool throwingAwayKeySheet;
    private bool scrunched;

    [Header("Story Mode Variable")]
    public bool keySheetDestroyed = false;

    // =========================================================
    // MESH QUALITY
    // =========================================================

    [Header("Mesh Quality")]
    [Range(10, 100)]
    public int subdivisions = 50;

    [Tooltip("Recalculate mesh bounds after deformation.")]
    public bool recalculateBounds = true;

    // =========================================================
    // SURFACE AND LIGHTING
    // =========================================================

    [Header("Surface and Lighting")]

    [Tooltip("Small local Z offset to prevent the paper intersecting the table. Adjust the sign if necessary.")]
    public float surfaceOffset = 0.002f;

    [Tooltip("Keep this enabled for consistent lighting while the paper is flat.")]
    public bool correctFlatNormals = true;

    // =========================================================
    // ANIMATION
    // =========================================================

    [Header("Animation")]
    public float scrunchDuration = 1.5f;

    public bool playOnStart = false;
    public bool useUnscaledTime = false;

    public bool automaticallyReturn = false;
    public float returnDuration = 1f;

    public AnimationCurve animationCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    // =========================================================
    // PAPER SIZE
    // =========================================================

    [Header("Paper Size")]

    [Range(0.01f, 1f)]
    public float finalXYScale = 0.28f;

    [Range(0.01f, 1f)]
    public float finalZScale = 0.4f;

    // =========================================================
    // FOLDING
    // =========================================================

    [Header("Folding")]

    [Range(0f, 3f)]
    public float foldIntensity = 1.2f;

    [Range(1f, 20f)]
    public float foldFrequency = 7f;

    [Range(0f, 3f)]
    public float foldDepth = 0.35f;

    [Range(0f, 2f)]
    public float secondaryFoldIntensity = 0.6f;

    [Range(1f, 30f)]
    public float secondaryFoldFrequency = 13f;

    // =========================================================
    // WRINKLES
    // =========================================================

    [Header("Wrinkles")]

    [Range(0f, 2f)]
    public float wrinkleIntensity = 0.5f;

    [Range(1f, 30f)]
    public float wrinkleFrequency = 18f;

    [Range(0f, 2f)]
    public float irregularity = 0.5f;

    [Range(0f, 2f)]
    public float noiseIntensity = 0.4f;

    // =========================================================
    // TWISTING
    // =========================================================

    [Header("Twisting")]

    [Range(-720f, 720f)]
    public float twistDegrees = 180f;

    [Range(-360f, 360f)]
    public float additionalRotation = 90f;

    [Range(0f, 2f)]
    public float lateralMovement = 0.3f;

    // =========================================================
    // BALL SHAPE
    // =========================================================

    [Header("Ball Shape")]

    [Range(0f, 10f)]
    public float domeHeight = 0.5f;

    [Range(0f, 2f)]
    public float radialPinch = 0.5f;

    [Range(0f, 2f)]
    public float asymmetry = 0.3f;

    // =========================================================
    // ANIMATION CURVES
    // =========================================================

    [Header("Animation Curves")]

    public AnimationCurve shrinkCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    public AnimationCurve wrinkleCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    public AnimationCurve twistCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    // =========================================================
    // RANDOMISATION
    // =========================================================

    [Header("Randomisation")]
    public int randomSeed = 42;

    // =========================================================
    // INTERNAL VARIABLES
    // =========================================================

    private MeshFilter meshFilter;
    private Mesh generatedMesh;
    private Mesh originalSharedMesh;

    private Vector3[] originalVertices;
    private Vector3[] deformedVertices;
    private Vector2[] uvs;

    private int[] triangles;

    private float paperWidth;
    private float paperHeight;

    private float currentProgress;

    private Coroutine animationCoroutine;

    public bool IsScrunching { get; private set; }

    public float CurrentProgress => currentProgress;

    // =========================================================
    // INITIALISATION
    // =========================================================

    private void Awake()
    {
        InitialiseMesh();

        if (playOnStart)
            Play();
    }

    private void Start()
    {
        interactable = GetComponent<Interactable>();

        keySheetRigidBody = GetComponent<Rigidbody>();
        keySheetConstantForce = GetComponent<ConstantForce>();
    }

    private void InitialiseMesh()
    {
        meshFilter = GetComponent<MeshFilter>();

        originalSharedMesh = meshFilter.sharedMesh;

        if (originalSharedMesh == null)
        {
            Debug.LogError("KeySheetScript: No original mesh found.", this);
            enabled = false;
            return;
        }

        paperWidth = originalSharedMesh.bounds.size.x;
        paperHeight = originalSharedMesh.bounds.size.y;

        int resolution = Mathf.Max(10, subdivisions);

        int vertexCount = (resolution + 1) * (resolution + 1);

        originalVertices = new Vector3[vertexCount];
        deformedVertices = new Vector3[vertexCount];
        uvs = new Vector2[vertexCount];

        triangles = new int[resolution * resolution * 6];

        // -----------------------------------------------------
        // GENERATE VERTICES
        // -----------------------------------------------------

        int index = 0;

        for (int y = 0; y <= resolution; y++)
        {
            for (int x = 0; x <= resolution; x++)
            {
                float u = (float)x / resolution;
                float v = (float)y / resolution;

                Vector3 vertex = new Vector3(
                    (u - 0.5f) * paperWidth,
                    (v - 0.5f) * paperHeight,
                    0f
                );

                originalVertices[index] = vertex;
                deformedVertices[index] = vertex;

                uvs[index] = new Vector2(u, v);

                index++;
            }
        }

        // -----------------------------------------------------
        // GENERATE TRIANGLES
        // -----------------------------------------------------

        int triangleIndex = 0;

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int bottomLeft = y * (resolution + 1) + x;
                int bottomRight = bottomLeft + 1;

                int topLeft = bottomLeft + resolution + 1;
                int topRight = topLeft + 1;

                // Winding that produces the bright front
                // orientation established in the previous version.

                triangles[triangleIndex++] = bottomLeft;
                triangles[triangleIndex++] = topLeft;
                triangles[triangleIndex++] = bottomRight;

                triangles[triangleIndex++] = bottomRight;
                triangles[triangleIndex++] = topLeft;
                triangles[triangleIndex++] = topRight;
            }
        }

        // -----------------------------------------------------
        // CREATE MESH
        // -----------------------------------------------------

        generatedMesh = new Mesh();

        generatedMesh.name = "Procedural Key Sheet";

        generatedMesh.MarkDynamic();

        if (vertexCount > 65535)
        {
            generatedMesh.indexFormat = IndexFormat.UInt32;
        }

        generatedMesh.vertices = originalVertices;
        generatedMesh.uv = uvs;
        generatedMesh.triangles = triangles;

        generatedMesh.RecalculateNormals();
        generatedMesh.RecalculateBounds();

        // Assign a unique mesh to this paper object.
        meshFilter.sharedMesh = generatedMesh;

        ApplyDeformation();
    }

    // =========================================================
    // EXISTING INTERACTION SYSTEM
    // =========================================================

    private void LateUpdate()
    {
        // Debug.Log("[KEY SHEET 01] Update started.");

        if (interactable == null)
        {
            Debug.LogWarning("[KEY SHEET EXIT 01] Interactable is NULL.");
            return;
        }

        // Debug.Log("[KEY SHEET 02] Interactable exists.");

        if (SettingsToday != null)
        {
            SettingsToday.SetActive(interactable.isSelected);
        }

        // Debug.Log("[KEY SHEET 03] Is selected: " + interactable.isSelected);

        // Finish the bucket disposal after the pickup animation.
        if (throwingAwayKeySheet)
        {
            WritingQuad.SetActive(false);
            SettingsToday.SetActive(false);
            Debug.Log("[KEY SHEET 04] Currently throwing away key sheet.");

            if (PlayerPickUpScript.Instance == null)
            {
                Debug.LogWarning("[KEY SHEET EXIT 02] PlayerPickUpScript.Instance is NULL.");
                return;
            }

            Debug.Log("[KEY SHEET 05] Pickup animation state: " +
                    PlayerPickUpScript.Instance.inAnimation);

            if (!PlayerPickUpScript.Instance.inAnimation)
            {
                Debug.Log("[KEY SHEET 06] Animation finished. Running cleanup.");

                ThrowAwayCleanUp();
                GiveGravity();

                throwingAwayKeySheet = false;
                ShowDescriptionScript.Instance.ClearCurrentBoxes();

                keySheetManager.SetRespawnButtonActive(true);
                Debug.Log("[KEY SHEET 07] Cleanup completed.");
            }

            return;
        }

        if (!interactable.isSelected)
        {
            // Debug.Log("[KEY SHEET EXIT 03] Key sheet is not selected.");
            return;
        }

        // Debug.Log("[KEY SHEET 08] Key sheet is selected.");

        if (!Input.GetMouseButtonDown(0))
        {
            // Normal exit: no mouse click this frame.
            return;
        }

        Debug.Log("[KEY SHEET 09] Left mouse button clicked.");

        PlayerPickUpScript pickup = PlayerPickUpScript.Instance;

        if (pickup == null)
        {
            Debug.LogWarning("[KEY SHEET EXIT 04] PlayerPickUpScript.Instance is NULL.");
            return;
        }

        Debug.Log("[KEY SHEET 10] PlayerPickUpScript exists.");
        Debug.Log("[KEY SHEET 11] sameObjectClicked: " + pickup.sameObjectClicked);
        Debug.Log("[KEY SHEET 12] anotherInteractableClicked: " +
                (pickup.anotherInteractableClicked != null
                    ? pickup.anotherInteractableClicked.gameObject.name
                    : "NULL"));

        if (pickup.sameObjectClicked)
        {
            Debug.Log("[KEY SHEET EXIT 05] Same object clicked.");

            pickup.sameObjectClicked = false;
            return;
        }

        if (pickup.anotherInteractableClicked == null)
        {
            Debug.LogWarning("[KEY SHEET EXIT 06] anotherInteractableClicked is NULL.");
            return;
        }

        GameObject clickedObject = pickup.anotherInteractableClicked.gameObject;

        Debug.Log("[KEY SHEET 13] Clicked object: " + clickedObject.name);

        if (WaterBucket == null)
        {
            Debug.LogError("[KEY SHEET EXIT 07] WaterBucket reference is NULL.");
            return;
        }

        Debug.Log("[KEY SHEET 14] Assigned bucket: " + WaterBucket.name);

        bool clickedBucket =
            clickedObject == WaterBucket ||
            clickedObject.transform.IsChildOf(WaterBucket.transform);

        Debug.Log("[KEY SHEET 15] Is clicked object the bucket? " + clickedBucket);

        if (clickedBucket)
        {
            Debug.Log("[KEY SHEET 16] BUCKET CLICKED. Starting scrunch animation.");

            Play();

            Debug.Log("[KEY SHEET 17] Play() called.");

            ThrowAwayKeySheet();

            Debug.Log("[KEY SHEET 18] ThrowAwayKeySheet() called.");

            pickup.skipUpdate = true;

            Debug.Log("[KEY SHEET 19] skipUpdate set to true.");
        }
        else
        {
            Debug.LogWarning("[KEY SHEET EXIT 08] Wrong object clicked: " +
                            clickedObject.name);

            pickup.wrongObjectClicked = true;
        }
    }

    private bool CheckAnotherObjectWaterBucket()
    {
        print("[][]A");
        if (PlayerPickUpScript.Instance == null)
            return false;
        print("[][]B");
        if (PlayerPickUpScript.Instance.anotherInteractableClicked == null)
            return false;
        print($"[][] {PlayerPickUpScript.Instance.anotherInteractableClicked.gameObject.name}");
        return PlayerPickUpScript.Instance
            .anotherInteractableClicked.gameObject == WaterBucket;
    }

    private void ThrowAwayKeySheet()
    {
        PlayerPickUpScript pickup = PlayerPickUpScript.Instance;

        if (pickup == null)
        {
            Debug.LogError("KeySheetScript: PlayerPickUpScript is missing.", this);
            return;
        }

        if (WaterBucketDestination == null)
        {
            Debug.LogError("KeySheetScript: WaterBucketDestination is missing.", this);
            return;
        }

        // Set the destination position.
        pickup.UpdateEndPosition(WaterBucketDestination);

        // Set the destination rotation.
        pickup.UpdateEndRotation(WaterBucketRotation);

        throwingAwayKeySheet = true;
        interactable.enabled = false;
    }

    private void ThrowAwayCleanUp()
    {
        PlayerPickUpScript.Instance.skipUpdate = false;

        PlayerPickUpScript.Instance.PutAnotherInteractableDown();

        PlayerPickUpScript.Instance.PutDownObject();

        PlayerPickUpScript.Instance.inAnimation = false;
    }

    private void GiveGravity()
    {
        if (keySheetRigidBody == null)
        {
            keySheetRigidBody = GetComponent<Rigidbody>();

            if (keySheetRigidBody == null)
            {
                keySheetRigidBody = gameObject.AddComponent<Rigidbody>();
            }
        }

        keySheetRigidBody.useGravity = true;
        keySheetRigidBody.isKinematic = false;

        if (keySheetConstantForce == null)
        {
            keySheetConstantForce = GetComponent<ConstantForce>();

            if (keySheetConstantForce == null)
            {
                keySheetConstantForce = gameObject.AddComponent<ConstantForce>();
            }
        }

        keySheetConstantForce.force = new Vector3(0f, -25f, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("KeySheetDeleteTrigger")) return;
        GetComponent<BoxCollider>().enabled = false;
        gameObject.SetActive(false);
        keySheetDestroyed = true;
        WaterBucket.GetComponent<WaterBucketScript>().TransitionToNewColor();
    }

    // =========================================================
    // PUBLIC ANIMATION CONTROLS
    // =========================================================

    public void Play()
    {
        AnimateTo(1f, scrunchDuration);
    }

    public void ResetPaper()
    {
        AnimateTo(0f, returnDuration);
    }

    public void Reverse()
    {
        AnimateTo(0f, scrunchDuration);
    }

    public void InstantlyScrunch()
    {
        StopAnimation();

        currentProgress = 1f;

        ApplyDeformation();
    }

    public void InstantlyReset()
    {
        StopAnimation();

        currentProgress = 0f;

        ApplyDeformation();
    }

    public void SetProgress(float progress)
    {
        StopAnimation();

        currentProgress = Mathf.Clamp01(progress);

        ApplyDeformation();
    }

    // =========================================================
    // ANIMATION MANAGEMENT
    // =========================================================

    private void AnimateTo(float target, float duration)
    {
        if (generatedMesh == null)
            return;

        StopAnimation();

        animationCoroutine = StartCoroutine(
            AnimateRoutine(target, duration)
        );
    }

    private void StopAnimation()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }

        IsScrunching = false;
    }

    private IEnumerator AnimateRoutine(float target, float duration)
    {
        IsScrunching = true;

        yield return AnimateSegment(target, duration);

        // Automatically unscrunch after reaching the ball shape.
        if (automaticallyReturn && target > 0.99f)
        {
            yield return AnimateSegment(0f, returnDuration);
        }

        IsScrunching = false;

        animationCoroutine = null;
    }

    private IEnumerator AnimateSegment(float target, float duration)
    {
        float start = currentProgress;
        float elapsed = 0f;

        if (duration <= 0f)
        {
            currentProgress = target;

            ApplyDeformation();

            yield break;
        }

        while (elapsed < duration)
        {
            float deltaTime = useUnscaledTime
                ? Time.unscaledDeltaTime
                : Time.deltaTime;

            elapsed += deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            float eased = animationCurve.Evaluate(t);

            currentProgress = Mathf.Lerp(start, target, eased);

            ApplyDeformation();

            yield return null;
        }

        currentProgress = target;

        ApplyDeformation();
    }

    // =========================================================
    // MESH DEFORMATION
    // =========================================================

    private void ApplyDeformation()
    {
        if (generatedMesh == null ||
            originalVertices == null ||
            deformedVertices == null)
        {
            return;
        }

        float p = currentProgress;

        float shrink = Mathf.Clamp01(shrinkCurve.Evaluate(p));
        float wrinkle = Mathf.Clamp01(wrinkleCurve.Evaluate(p));
        float twist = Mathf.Clamp01(twistCurve.Evaluate(p));

        float rotation = twistDegrees * Mathf.Deg2Rad * twist;

        float additionalRot =
            additionalRotation * Mathf.Deg2Rad * twist;

        float cos = Mathf.Cos(rotation);
        float sin = Mathf.Sin(rotation);

        float extraCos = Mathf.Cos(additionalRot);
        float extraSin = Mathf.Sin(additionalRot);

        float seedX = randomSeed * 0.173f;
        float seedY = randomSeed * 0.317f;

        // -----------------------------------------------------
        // DEFORM EACH VERTEX
        // -----------------------------------------------------

        for (int i = 0; i < originalVertices.Length; i++)
        {
            Vector3 original = originalVertices[i];

            float nx = original.x / (paperWidth * 0.5f);
            float ny = original.y / (paperHeight * 0.5f);

            float radius = Mathf.Sqrt(nx * nx + ny * ny);

            // Noise.
            float noise = Mathf.PerlinNoise(
                nx * 3f + seedX,
                ny * 3f + seedY
            );

            float noise2 = Mathf.PerlinNoise(
                nx * 5f + seedY,
                ny * 5f + seedX
            );

            float irregular = (noise - 0.5f) * 2f;

            float irregular2 = (noise2 - 0.5f) * 2f;

            // Primary fold.
            float fold1 = Mathf.Sin(
                (nx * 0.8f + ny * 0.6f) *
                foldFrequency * Mathf.PI + seedX
            );

            // Secondary fold.
            float fold2 = Mathf.Sin(
                (nx * -0.5f + ny * 1.1f) *
                secondaryFoldFrequency * Mathf.PI + seedY
            );

            // Fine wrinkles.
            float wrinkles = Mathf.Sin(
                (nx + ny * 0.7f) *
                wrinkleFrequency * Mathf.PI +
                irregular * irregularity * 4f + seedX
            );

            // Combine folds.
            float foldZ =
                fold1 * foldIntensity * foldDepth +
                fold2 * secondaryFoldIntensity * foldDepth +
                wrinkles * wrinkleIntensity * foldDepth;

            foldZ *= wrinkle;

            // Irregular surface variation.
            foldZ += irregular *
                noiseIntensity * foldDepth * wrinkle;

            foldZ += irregular2 *
                asymmetry * foldDepth * wrinkle;

            // Rounded dome.
            float dome = (1f - Mathf.Clamp01(
                radius / 1.4142f
            )) * domeHeight * shrink;

            float z = (foldZ + dome) * finalZScale;

            // -------------------------------------------------
            // COMPRESS PAPER
            // -------------------------------------------------

            float pinch = 1f -
                radialPinch * shrink *
                (0.3f + noise * 0.7f);

            // Prevent negative scale and triangle inversion.
            pinch = Mathf.Max(0.05f, pinch);

            float x = nx * paperWidth * 0.5f;
            float y = ny * paperHeight * 0.5f;

            float compressedX = x * Mathf.Lerp(
                1f, finalXYScale, shrink
            ) * pinch;

            float compressedY = y * Mathf.Lerp(
                1f, finalXYScale, shrink
            ) * pinch;

            // Lateral folding movement.
            compressedX +=
                Mathf.Sin(ny * foldFrequency * Mathf.PI + seedX)
                * lateralMovement * shrink * 0.1f;

            compressedY +=
                Mathf.Cos(nx * secondaryFoldFrequency * Mathf.PI + seedY)
                * lateralMovement * shrink * 0.1f;

            // -------------------------------------------------
            // ROTATE PAPER
            // -------------------------------------------------

            float rotatedX =
                compressedX * cos - compressedY * sin;

            float rotatedY =
                compressedX * sin + compressedY * cos;

            float finalX =
                rotatedX * extraCos - rotatedY * extraSin;

            float finalY =
                rotatedX * extraSin + rotatedY * extraCos;

            // -------------------------------------------------
            // FINAL POSITION
            // -------------------------------------------------

            deformedVertices[i] = new Vector3(
                finalX,
                finalY,
                z + surfaceOffset
            );
        }

        // -----------------------------------------------------
        // UPDATE MESH
        // -----------------------------------------------------

        generatedMesh.vertices = deformedVertices;

        // Recalculate normals to maintain surface lighting.
        generatedMesh.RecalculateNormals();

        if (recalculateBounds)
        {
            generatedMesh.RecalculateBounds();
        }

        // Flat paper has perfectly consistent normals.
        // The generated triangle winding faces local -Z.
        if (correctFlatNormals && p < 0.0001f)
        {
            Vector3 flatNormal = Vector3.back;

            Vector3[] normals = generatedMesh.normals;

            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = flatNormal;
            }

            generatedMesh.normals = normals;
        }
    }

    // =========================================================
    // CLEANUP
    // =========================================================

    private void OnDestroy()
    {
        if (meshFilter != null &&
            meshFilter.sharedMesh == generatedMesh)
        {
            meshFilter.sharedMesh = originalSharedMesh;
        }

        if (generatedMesh != null)
        {
            if (Application.isPlaying)
            {
                Destroy(generatedMesh);
            }
            else
            {
                DestroyImmediate(generatedMesh);
            }
        }
    }
}
