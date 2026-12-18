using System;
using System.Collections.Generic;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;

public class ShowRotorElectricityScript : MonoBehaviour
{
    public static ShowRotorElectricityScript Instance;
    
    private GameObject rotorLeft;
    private GameObject rotorMiddle;
    private GameObject rotorRight;
    
    [Header("Reflector")]
    [SerializeField] private GameObject[] Reflector;

    [Header("Wire")]
    [SerializeField] private List<SplineElectricityWire> wireList;
    private SplineElectricityWire currentWireRunning;
    private SplineElectricityWire currentWireStopping;
    private int currentWireIndexRunning = 0;
    private int currentWireIndexStopping = 0;


    [Header("Animation Settings")]
    public float timeToFade = 1f;
    private bool runElectricCurrent = false;
    private bool stopElectricCurrent = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SetWireEnableState(false);
    }

    void Update()
    {
        if (runElectricCurrent)
        {
            AnimateElectricCurrentRunning();
        }
        else if (stopElectricCurrent)
        {
            AnimateElectricCurrentStopping();
        }
    }

    ///  HELPER FUNCTIONS

    private void GetCurrentRotor()
    {
        rotorLeft =
            GameManagerScript.Instance.ReturnRotor(3).gameObject;

        rotorMiddle =
            GameManagerScript.Instance.ReturnRotor(2).gameObject;

        rotorRight =
            GameManagerScript.Instance.ReturnRotor(1).gameObject;
    }

    private void FadeRotors(float duration)
    {
        if (rotorLeft != null)
            ObjectFadeManager.FadeObject(rotorLeft, duration, false);

        if (rotorMiddle != null)
            ObjectFadeManager.FadeObject(rotorMiddle, duration, false);

        if (rotorRight != null)
            ObjectFadeManager.FadeObject(rotorRight, duration, false);

        if (Reflector != null)
        {
            foreach (GameObject reflectorObject in Reflector)
            {   
                ObjectFadeManager.FadeObject(reflectorObject, duration, false);
            }
        }
    }

    private void FadeInRotors(float duration)
    {
        if (rotorLeft != null)
            ObjectFadeManager.FadeInObject(rotorLeft, duration, false);

        if (rotorMiddle != null)
            ObjectFadeManager.FadeInObject(rotorMiddle, duration, false);

        if (rotorRight != null)
            ObjectFadeManager.FadeInObject(rotorRight, duration, false);
                        
        if (Reflector != null)
        {
            foreach (GameObject reflectorObject in Reflector)
            {   
                ObjectFadeManager.FadeInObject(reflectorObject, duration, false);
            }
        }
    }

    ///

    public void StartWireAnimation()
    {
        SetWireEnableState(true);
        GetCurrentRotor();
        FadeRotors(timeToFade);
        runElectricCurrent = true;
        currentWireIndexRunning = 0;
        currentWireRunning = wireList[currentWireIndexRunning];
        currentWireRunning.StartElectricity();
    }

    private void AnimateElectricCurrentRunning()
    {
        if (!currentWireRunning.IsOn) return;

        currentWireIndexRunning++;
        if (currentWireIndexRunning >= wireList.Count)
        {
            runElectricCurrent = false;
            return;
        }
        currentWireRunning = wireList[currentWireIndexRunning];
        currentWireRunning.StartElectricity();
    }

    public void StopWireAnimation()
    {
        GetCurrentRotor();
        FadeInRotors(timeToFade);
        stopElectricCurrent = true;
        currentWireIndexStopping = 0;
        currentWireStopping = wireList[currentWireIndexStopping];
        currentWireStopping.StopElectricity();
    }

    private void AnimateElectricCurrentStopping()
    {
        if (!currentWireStopping.IsOff) return;

        currentWireIndexStopping++;
        if (currentWireIndexStopping >= wireList.Count)
        {
            stopElectricCurrent = false;
            if (!runElectricCurrent) SetWireEnableState(false);
            return;
        }
        currentWireStopping = wireList[currentWireIndexStopping];
        currentWireStopping.StopElectricity();
    }

    /////
    /// 
    private void SetWireEnableState(bool active)
    {
        foreach (SplineElectricityWire wire in wireList)
        {
            wire.gameObject.SetActive(active);
        }
    }

}