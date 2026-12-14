using UnityEngine;
using GogoGaga.OptimizedRopesAndCables;
using System.Collections.Generic;

public class ReflectorScript : MonoBehaviour
{
    public Transform startHoldersContainer;
    public Transform ropesContainer;

    public string cipherKey = "YRUHQSLDPXNGO";

    [Header("Rope Animation")]
    public List<RopeElectricityWire> ropeElectricityWires = new();

    public RopeElectricityWire ropeTurningOff;
    private const int RotorSize = 13;
    public int physicalOffset = 0;

    // Start is called before the first frame update
    void Start()
    {
        AssignRopes();
    }

    public void AssignRopes()
    {
        if (startHoldersContainer == null ||
            ropesContainer == null)
        {
            Debug.LogError("POIUY: Missing rotor containers.");
            return;
        }

        cipherKey = cipherKey.Trim().ToUpper();

        if (cipherKey.Length != RotorSize)
        {
            Debug.LogError($"POIUY: Invalid cipher key length. {cipherKey.Length} {RotorSize}");
            return;
        }

        if (startHoldersContainer.childCount < RotorSize ||
            ropesContainer.childCount < RotorSize)
        {
            Debug.LogError("POIUY: Containers need 13 children.");
            return;
        }

        for (int i = 0; i < RotorSize; i++)
        {
            int mappedIndex = cipherKey[i] - 'A';

            Transform startHolder = GetStartHolder(i);
            Transform endHolder = GetStartHolder(mappedIndex);
            print($"(i = {i}, cipherKey[i] = {cipherKey[i]}, mappedIndex = {mappedIndex}");

            Transform ropeChild = ropesContainer.GetChild(i);

            Rope rope = ropeChild.GetComponent<Rope>();

            if (rope == null)
            {
                Debug.LogError(
                    $"POIUY: Missing Rope on {ropeChild.name}"
                );
                continue;
            }

            rope.SetStartPoint(startHolder, instantAssign: true);
            rope.SetEndPoint(endHolder, instantAssign: true);

            rope.RecalculateRope();

            ropeChild.gameObject.SetActive(false);
        }

        ropeElectricityWires.Clear();
        ropeTurningOff = null;
    }

    public Transform GetStartHolder(int logicalIndex)
    {
        return startHoldersContainer.GetChild(
            GetPhysicalIndex(logicalIndex)
        );
    }

    public int GetPhysicalIndex(int logicalIndex)
    {
        return Mod26(logicalIndex + physicalOffset);
    }

    private int Mod26(int value)
    {

        int RotorSize = 26;
        return (value % RotorSize + RotorSize) % RotorSize;
    }


    // --------------------------------------------------
    // VISIBILITY
    // --------------------------------------------------

    public void ChangeAllRopesEnabled(bool state)
    {
        for (int i = 0; i < RotorSize; i++)
        {
            ropesContainer.GetChild(i).gameObject.SetActive(state);
        }
    }

    public void ChangeSpecificRopesEnabled(int index, bool state)
    {
        if (index < 0 || index >= RotorSize)
            return;

        ropesContainer.GetChild(index).gameObject.SetActive(state);
    }


    // --------------------------------------------------
    // ANIMATION
    // --------------------------------------------------

    public RopeElectricityWire LightUpRotor(
        int index,
        bool reverse = false
    )
    {
        if (index < 0 || index >= RotorSize)
            return null;

        GameObject ropeObject = ropesContainer.GetChild(index).gameObject;

        ropeObject.SetActive(true);

        RopeElectricityWire rope =
            ropeObject.GetComponent<RopeElectricityWire>();

        if (rope == null)
        {
            Debug.LogError(
                $"POIUY: Missing RopeElectricityWire on {ropeObject.name}"
            );

            return null;
        }

        rope.SetReverseDirection(reverse);
        rope.StartElectricity();

        ropeElectricityWires.Add(rope);

        return rope;
    }

    public bool RotorFullyOn()
    {
        if (ropeElectricityWires.Count == 0)
            return false;

        RopeElectricityWire rope =
            ropeElectricityWires[ropeElectricityWires.Count - 1];

        return rope != null && rope.IsOn;
    }

    // --------------------------------------------------
    // TURN OFF
    // --------------------------------------------------

    public RopeElectricityWire TurnOffRotor()
    {
        if (ropeElectricityWires.Count == 0)
            return null;

        ropeTurningOff = ropeElectricityWires[0];

        if (ropeTurningOff == null)
        {
            ropeElectricityWires.RemoveAt(0);
            return null;
        }

        ropeTurningOff.StopElectricity();

        ropeElectricityWires.RemoveAt(0);

        return ropeTurningOff;
    }

    public bool RotorFullyOff()
    {
        return ropeTurningOff == null || ropeTurningOff.IsOff;
    }

}
