using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeskLampScript : MonoBehaviour
{
    [Header("Light GameObjects")]
    [SerializeField] private GameObject lampBulbLight;
    [SerializeField] private GameObject lampBulbLight2;
    [SerializeField] private GameObject directionalLight;
    [SerializeField] private GameObject ambientLight;

    [Header("Switch State")]
    public bool lightCurrentlyOn = true;

    [Header("Startup Flicker Settings")]
    [SerializeField] private float startupFlickerDuration = 1.0f;
    [SerializeField] private float flickerInterval = 0.06f;

    [Header("Periodic Dim Settings")]
    public bool enablePeriodicDim = true;
    [SerializeField] private float dimCheckInterval = 10f;
    [SerializeField, Range(0f, 1f)] private float dimChance = 0.5f; // 50% chance every 10s
    [SerializeField, Range(0.1f, 10f)] private float dimMultiplier = 0.4f; // Drops to 40% brightness
    [SerializeField] private float dimDuration = 0.35f;

    private Light _bulb1;
    private Light _bulb2;
    private Light _ambient;

    private float _bulb1DefaultIntensity;
    private float _bulb2DefaultIntensity;
    private float _ambientDefaultIntensity;

    private Coroutine _activeRoutine;

    private void Awake()
    {
        // Cache Light components and store their starting intensities
        if (lampBulbLight != null && lampBulbLight.TryGetComponent(out _bulb1))
            _bulb1DefaultIntensity = _bulb1.intensity;

        if (lampBulbLight2 != null && lampBulbLight2.TryGetComponent(out _bulb2))
            _bulb2DefaultIntensity = _bulb2.intensity;

        if (ambientLight != null && ambientLight.TryGetComponent(out _ambient))
            _ambientDefaultIntensity = _ambient.intensity;
    }

    private void Start()
    {
        // Sync initial state on scene start
        SetLightsActive(lightCurrentlyOn);
        ResetIntensities();

        if (lightCurrentlyOn && enablePeriodicDim)
        {
            _activeRoutine = StartCoroutine(PeriodicDimLoop());
        }
    }

    public void FlickLightSwitch()
    {
        lightCurrentlyOn = !lightCurrentlyOn;

        // Stop any running flicker or dim routine before changing state
        if (_activeRoutine != null)
        {
            StopCoroutine(_activeRoutine);
            _activeRoutine = null;
        }

        if (lightCurrentlyOn)
        {
            _activeRoutine = StartCoroutine(TurnOnSequence());
        }
        else
        {
            ResetIntensities();
            SetLightsActive(false);
        }
    }

    private IEnumerator TurnOnSequence()
    {
        float elapsed = 0f;

        while (elapsed < startupFlickerDuration)
        {
            bool toggleState = Random.value > 0.4f;
            SetLightsActive(toggleState);

            if (toggleState)
            {
                SetIntensities(Random.Range(0.3f, 2f));
            }

            yield return new WaitForSeconds(flickerInterval);
            elapsed += flickerInterval;
        }

        SetLightsActive(true);
        ResetIntensities();

        if (enablePeriodicDim)
        {
            _activeRoutine = StartCoroutine(PeriodicDimLoop());
        }
    }

    private IEnumerator PeriodicDimLoop()
    {
        while (lightCurrentlyOn)
        {
            yield return new WaitForSeconds(dimCheckInterval);

            // Re-check conditions after waiting 10 seconds
            if (!lightCurrentlyOn || !enablePeriodicDim) continue;

            if (Random.value <= dimChance)
            {
                SetIntensities(dimMultiplier);
                yield return new WaitForSeconds(dimDuration);
                ResetIntensities();
            }
        }
    }

    private void SetLightsActive(bool state)
    {
        if (lampBulbLight != null) lampBulbLight.SetActive(state);
        if (lampBulbLight2 != null) lampBulbLight2.SetActive(state);
        if (ambientLight != null) ambientLight.SetActive(state);
    }

    private void SetIntensities(float multiplier)
    {
        if (_bulb1 != null) _bulb1.intensity = _bulb1DefaultIntensity * multiplier;
        if (_bulb2 != null) _bulb2.intensity = _bulb2DefaultIntensity * multiplier;
        if (_ambient != null) _ambient.intensity = _ambientDefaultIntensity * multiplier;
    }

    private void ResetIntensities()
    {
        SetIntensities(1f);
    }
}