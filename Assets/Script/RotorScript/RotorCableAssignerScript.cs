// using UnityEngine;
// using GogoGaga.OptimizedRopesAndCables;
// using System.Collections.Generic;

// public class RotorCableAssignerScript : MonoBehaviour
// {
//     [Header("Parent Containers")]
//     public Transform startHoldersContainer;
//     public Transform endHoldersContainer;
//     public Transform ropesContainer;

//     [Header("Cipher Configuration")]
//     public string cipherKey = "EKMFLGDQVZNTOWYHXUSPAIBRCJ";

//     [Header("Rope Animation")]
//     public List<RopeElectricityWire> ropeElectricityWires = new List<RopeElectricityWire>();

//     public RopeElectricityWire ropeTurningOff;

//     private void Start()
//     {
//         AssignRopes();
//         // print("CIPHER TEXT + " + cipherKey);
//     }

//     public void AssignRopes()
//     {
//         if (startHoldersContainer == null || endHoldersContainer == null || ropesContainer == null)
//         {
//             // print($"{cipherKey} {startHoldersContainer} {endHoldersContainer} {ropesContainer}");
//             // Debug.LogError("[RopeAssigner] Assign all 3 parent containers in the Inspector!");
//             return;
//         }

//         cipherKey = cipherKey.Trim().ToUpper();
//         if (cipherKey.Length != 26)
//         {
//             // Debug.LogError($"[RopeAssigner] Cipher key must be 26 characters long. Current length: {cipherKey.Length}");
//             return;
//         }

//         for (int i = 0; i < 26; i++)
//         {
//             int mappedIndex = cipherKey[i] - 'A'; // e.g. 'A' -> 0, 'E' -> 4

//             // Fetch children in hierarchy order (0..25)
//             Transform startChild = startHoldersContainer.GetChild(i);
//             Transform endChild = endHoldersContainer.GetChild(mappedIndex);
//             Transform ropeChild = ropesContainer.GetChild(i);

//             // Fetch GogoGaga's Rope component
//             Rope ropeComponent = ropeChild.GetComponent<Rope>();

//             if (ropeComponent != null)
//             {
//                 // Set points and force instant mesh recalculation
//                 // print($"ropeComponent = {ropeComponent},    startChild = {startChild},      endChild = {endChild},        {cipherKey}");
//                 ropeComponent.SetStartPoint(startChild, instantAssign: true);
//                 ropeComponent.SetEndPoint(endChild, instantAssign: true);
//                 ropeComponent.RecalculateRope();
//                 ropeComponent.gameObject.SetActive(false);
//             }
//             else
//             {
//                 // Debug.LogError($"[RopeAssigner] No 'Rope' component found on '{ropeChild.name}' at index {i}");
//             }
//         }

//         // Debug.Log("<color=green>[RopeAssigner] Successfully mapped and assigned all 26 ropes!</color>");
//     }

//     public void ChangeAllRopesEnabled(bool newState)
//     {
//         for (int i = 0; i < 26; i++)
//         {
//             ropesContainer.GetChild(i).gameObject.SetActive(newState);
//         }
//     }

//     public void ChangeSpecificRopesEnabled(int ropeNumber, bool newState)
//     {
//         print("ROPE START ACTIVATING UP");
//         ropesContainer.GetChild(ropeNumber).gameObject.SetActive(newState);
//         print("ROPE FINISHED ACTIVATING");
//     }

//     public RopeElectricityWire LightUpRotor(int index, bool reverse = false)
//     {
//         print("ROPE Light UP");
//         ChangeSpecificRopesEnabled(index, true);
//         GameObject ropeChild = ropesContainer.GetChild(index).gameObject;
//         RopeElectricityWire rope = ropeChild.GetComponent<RopeElectricityWire>();
//         rope.SetReverseDirection(reverse);
//         rope.StartElectricity();
//         ropeElectricityWires.Add(rope);
//         return rope;
//     }

//     public bool RotorFullyOn()
//     {
//         RopeElectricityWire rope = ropeElectricityWires[ropeElectricityWires.Count - 1];
//         return rope.IsOn;
//     }

//     public RopeElectricityWire TurnOffRotor()
//     {
//         if (ropeElectricityWires.Count <= 0) return null;
//         ropeTurningOff = ropeElectricityWires[0];
//         ropeTurningOff.StopElectricity();
//         ropeElectricityWires.RemoveAt(0);
//         return ropeTurningOff;
//     }

//     public bool RotorFullyOff()
//     {
//         if (ropeTurningOff == null) return true;
//         return ropeTurningOff.IsOff;
//     }
// }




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
