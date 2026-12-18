using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;
using System;

public enum CableType
{
    KeyToPlug,
    PlugToKey,
    PlugToRotor,
    RotorToPlug,
    InputWheelIn,
    InputWheelOut,
    Bulb
}

public enum InsulatorType { 
    KeyToPlug, 
    PlugToRotor, 
    Bulb,
    InputWheel

}
public class InsulatorCableAnimator : MonoBehaviour
{
    [Header("Insulator Object")]
    [SerializeField] private GameObject KeyToPlugInsulator;
    [SerializeField] private GameObject PlugToRotorInsulator;
    [SerializeField] private GameObject BulbInsulator;
    [SerializeField] private GameObject InputWheel;

    [Header("Key Plug Cable")]
    [SerializeField] private SplineElectricityWire KeyToPlugCable;
    [SerializeField] private SplineElectricityWire PlugToKeyCable;

    [Header("Plug Rotor Cable")]
    [SerializeField] private SplineElectricityWire PlugToRotorCable;
    [SerializeField] private SplineElectricityWire RotorToPlugCable;

    [Header("Input Wheel Cable")]
    [SerializeField] private SplineElectricityWire InputWheelInCable;
    [SerializeField] private SplineElectricityWire InputWheelOutCable;

    [Header("Bulb Cable")]
    [SerializeField] private SplineElectricityWire BulbCable;

    void Start()
    {
        SetInsulatorFade(InsulatorType.KeyToPlug, false);
        SetInsulatorFade(InsulatorType.PlugToRotor, false);
        SetInsulatorFade(InsulatorType.Bulb, false);
        SetInsulatorFade(InsulatorType.InputWheel, false);
    }

    public void SetInsulatorFade(InsulatorType type, bool fade)
    {
        GameObject target = type switch
        {
            InsulatorType.KeyToPlug   => KeyToPlugInsulator,
            InsulatorType.PlugToRotor => PlugToRotorInsulator,
            InsulatorType.Bulb        => BulbInsulator,
            InsulatorType.InputWheel        => InputWheel,
            _ => null
        };

        if (target == null) return;

        SetCableActive(type, fade);

        if (fade) ObjectFadeManager.FadeObject(target);
        else      ObjectFadeManager.FadeInObject(target);
    }

    private void SetCableActive(InsulatorType insulator, bool cableFade)
    {
        if (insulator == InsulatorType.KeyToPlug)
        {
            KeyToPlugCable.gameObject.SetActive(cableFade);
            PlugToKeyCable.gameObject.SetActive(cableFade);
        }

        else if (insulator == InsulatorType.PlugToRotor)
        {
            PlugToRotorCable.gameObject.SetActive(cableFade);
            RotorToPlugCable.gameObject.SetActive(cableFade);
        }

        else if (insulator == InsulatorType.Bulb)
        {
            BulbCable.gameObject.SetActive(cableFade);
        }
        
        else if (insulator == InsulatorType.InputWheel)
        {
            InputWheelInCable.gameObject.SetActive(cableFade);
            InputWheelOutCable.gameObject.SetActive(cableFade);
        }
    }

    public void SetCableElectricity(CableType cable, bool start)
    {
        SplineElectricityWire target = GetCable(cable);

        if (target == null) return;

        if (start)
            target.StartElectricity();
        else
            target.StopElectricity();
    }

    private SplineElectricityWire GetCable(CableType cable)
    {
        SplineElectricityWire target = cable switch
        {
            CableType.KeyToPlug     => KeyToPlugCable,
            CableType.PlugToKey     => PlugToKeyCable,
            CableType.PlugToRotor   => PlugToRotorCable,
            CableType.RotorToPlug   => RotorToPlugCable,
            CableType.InputWheelIn  => InputWheelInCable,
            CableType.InputWheelOut => InputWheelOutCable,
            CableType.Bulb          => BulbCable,
            _ => null
        };
        return target;
    }

    public void DisableAllCable()
    {

        foreach (CableType cable in Enum.GetValues(typeof(CableType)))
        {
            SplineElectricityWire splineCable = GetCable(cable);
            if (splineCable != null) splineCable.TurnElectricityOffImmediately();
        }

        foreach (InsulatorType insulator in Enum.GetValues(typeof(InsulatorType))) 
        {
            SetInsulatorFade(insulator, false);
        }
    }


}
