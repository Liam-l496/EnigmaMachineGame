using UnityEngine;
using GogoGaga.OptimizedRopesAndCables;
using System.Collections.Generic;

public class RotorCableAssignerScript : MonoBehaviour
{
    [Header("Parent Containers")]
    public Transform startHoldersContainer;
    public Transform endHoldersContainer;
    public Transform ropesContainer;

    [Header("Cipher Configuration")]
    public string cipherKey = "EKMFLGDQVZNTOWYHXUSPAIBRCJ";

    [Header("Physical Alignment")]
    [Tooltip("Rotational offset of the physical connector layout.")]
    public int physicalOffset = 0;

    [Header("Rope Animation")]
    public List<RopeElectricityWire> ropeElectricityWires = new();

    public RopeElectricityWire ropeTurningOff;

    private const int RotorSize = 26;

    private int Mod26(int value)
    {
        return (value % RotorSize + RotorSize) % RotorSize;
    }

    private void Start()
    {
        AssignRopes();
    }

    // --------------------------------------------------
    // PHYSICAL CONNECTOR MAPPING
    // --------------------------------------------------

    public int GetPhysicalIndex(int logicalIndex)
    {
        return Mod26(logicalIndex + physicalOffset);
    }

    public int GetLogicalIndex(int physicalIndex)
    {
        return Mod26(physicalIndex - physicalOffset);
    }

    public Transform GetStartHolder(int logicalIndex)
    {
        return startHoldersContainer.GetChild(
            GetPhysicalIndex(logicalIndex)
        );
    }

    public Transform GetEndHolder(int logicalIndex)
    {
        return endHoldersContainer.GetChild(
            GetPhysicalIndex(logicalIndex)
        );
    }

    // --------------------------------------------------
    // ROPE ASSIGNMENT
    // --------------------------------------------------

    public void AssignRopes()
    {
        if (startHoldersContainer == null ||
            endHoldersContainer == null ||
            ropesContainer == null)
        {
            Debug.LogError("POIUY: Missing rotor containers.");
            return;
        }

        cipherKey = cipherKey.Trim().ToUpper();

        if (cipherKey.Length != RotorSize)
        {
            Debug.LogError("POIUY: Invalid cipher key length.");
            return;
        }

        if (startHoldersContainer.childCount < RotorSize ||
            endHoldersContainer.childCount < RotorSize ||
            ropesContainer.childCount < RotorSize)
        {
            Debug.LogError("POIUY: Containers need 26 children.");
            return;
        }

        for (int i = 0; i < RotorSize; i++)
        {
            int mappedIndex = cipherKey[i] - 'A';

            Transform startHolder = GetStartHolder(i);
            Transform endHolder = GetEndHolder(mappedIndex);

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
