// using System;
// using System.Collections.Generic;
// using UnityEngine;

// public class ShowRotorElectricityScript : MonoBehaviour
// {
//     public static ShowRotorElectricityScript Instance;

//     private GameObject rotorLeft;
//     private GameObject rotorMiddle;
//     private GameObject rotorRight;

//     [Header("Animation Settings")]
//     public float timeToFade = 1f;

//     private readonly List<ElectricWireEnum> enumList =
//         new List<ElectricWireEnum>();

//     private readonly List<int> wireIndexList =
//         new List<int>();

//     private RopeElectricityWire currentRope;

//     private bool startCurrent;
//     private bool stopCurrent;
//     private bool stopRequested;
//     private bool waitingForStop;

//     private int startIndex;
//     private int stopIndex;

//     private Transform previousExitHolder;

//     private readonly ElectricWireEnum[] rotorAnimationArray =
//     {
//         ElectricWireEnum.Rotor1,
//         ElectricWireEnum.Rotor2,
//         ElectricWireEnum.Rotor3,
//         ElectricWireEnum.Reflector,
//         ElectricWireEnum.Rotor3Reverse,
//         ElectricWireEnum.Rotor2Reverse,
//         ElectricWireEnum.Rotor1Reverse
//     };

//     // --------------------------------------------------
//     // INITIALISATION
//     // --------------------------------------------------

//     private void Awake()
//     {
//         if (Instance != null && Instance != this)
//         {
//             Destroy(gameObject);
//             return;
//         }

//         Instance = this;
//         DontDestroyOnLoad(gameObject);
//     }

//     private void Update()
//     {
//         if (startCurrent)
//             UpdateStartAnimation();
//         else if (stopCurrent)
//             UpdateStopAnimation();
//     }

//     // --------------------------------------------------
//     // START ELECTRIC CURRENT
//     // --------------------------------------------------

//     public void StartElectricCurrent(char keyPressed)
//     {
//         if (startCurrent || stopCurrent)
//             return;

//         keyPressed = char.ToUpperInvariant(keyPressed);

//         if (keyPressed < 'A' || keyPressed > 'Z')
//             return;

//         GetCurrentRotor();

//         enumList.Clear();
//         wireIndexList.Clear();

//         currentRope = null;
//         previousExitHolder = null;

//         startIndex = 0;
//         stopIndex = 0;

//         stopRequested = false;
//         waitingForStop = false;

//         FadeRotors(timeToFade);

//         int inputValue = keyPressed - 'A';

//         var (enums, ints) =
//             GameManagerScript.Instance.ReturnEncryptedPath(inputValue);

//         // Build the complete physical wire sequence.
//         bool hasReachedReflector = false;

//         for (int i = 0; i < enums.Count; i++)
//         {
//             ElectricWireEnum animation = enums[i];

//             if (!IsRotorAnimation(animation))
//             {
//                 // The reflector marks the transition from forward
//                 // to reverse travel.
//                 if (animation == ElectricWireEnum.Reflector)
//                 {
//                     hasReachedReflector = true;
//                     previousExitHolder = null;
//                 }

//                 continue;
//             }

//             if (i <= 0 || i - 1 >= ints.Count)
//             {
//                 Debug.LogError(
//                     $"POIUY ERROR: Cannot determine signal for {animation}"
//                 );
//                 return;
//             }

//             int signalValue = ints[i - 1];

//             int wireIndex = CalculatePhysicalWireIndex(
//                 signalValue,
//                 animation
//             );

//             if (wireIndex < 0 || wireIndex >= 26)
//             {
//                 Debug.LogError(
//                     $"POIUY ERROR: Invalid wire index {wireIndex}"
//                 );
//                 return;
//             }

//             enumList.Add(animation);
//             wireIndexList.Add(wireIndex);

//             Debug.Log(
//                 $"POIUY PATH | {animation} | " +
//                 $"Signal: {signalValue} | " +
//                 $"Physical Wire: {wireIndex} | " +
//                 $"Reverse Journey: {hasReachedReflector}"
//             );
//         }

//         if (enumList.Count == 0)
//             return;

//         startCurrent = true;
//         stopCurrent = false;

//         Debug.Log("POIUY STARTING ELECTRIC CURRENT");
//     }

//     // --------------------------------------------------
//     // START ANIMATION
//     // --------------------------------------------------

//     private void UpdateStartAnimation()
//     {
//         if (currentRope != null && !currentRope.IsOn)
//             return;

//         if (startIndex >= enumList.Count)
//         {
//             startCurrent = false;
//             currentRope = null;

//             Debug.Log("POIUY ALL WIRES ACTIVATED");

//             if (stopRequested)
//                 BeginStopAnimation();

//             return;
//         }

//         currentRope = LightAnimationOn(
//             enumList[startIndex],
//             wireIndexList[startIndex]
//         );

//         startIndex++;
//     }

//     // --------------------------------------------------
//     // STOP ELECTRIC CURRENT
//     // --------------------------------------------------

//     public void StopElectricCurrent()
//     {
//         if (stopCurrent || stopRequested)
//             return;

//         if (!startCurrent && enumList.Count == 0)
//             return;

//         stopRequested = true;

//         GetCurrentRotor();
//         FadeInRotors(timeToFade + 5f);

//         if (!startCurrent)
//             BeginStopAnimation();
//     }

//     private void BeginStopAnimation()
//     {
//         startCurrent = false;
//         stopCurrent = true;

//         stopIndex = 0;
//         waitingForStop = false;

//         currentRope = null;

//         Debug.Log("POIUY STARTING WIRE SHUTDOWN");
//     }

//     private void UpdateStopAnimation()
//     {
//         if (stopIndex >= enumList.Count)
//         {
//             stopCurrent = false;
//             stopRequested = false;

//             enumList.Clear();
//             wireIndexList.Clear();

//             currentRope = null;

//             Debug.Log("POIUY ALL WIRES DEACTIVATED");
//             return;
//         }

//         if (!waitingForStop)
//         {
//             currentRope = LightAnimationOff(
//                 enumList[stopIndex]
//             );

//             waitingForStop = true;

//             if (currentRope == null)
//             {
//                 stopIndex++;
//                 waitingForStop = false;
//             }

//             return;
//         }

//         if (currentRope != null && !currentRope.IsOff)
//             return;

//         if (currentRope != null)
//             currentRope.gameObject.SetActive(false);

//         currentRope = null;

//         stopIndex++;
//         waitingForStop = false;
//     }

//     // --------------------------------------------------
//     // PHYSICAL WIRE INDEX CALCULATION
//     // --------------------------------------------------


//     private int CalculatePhysicalWireIndex(
//         int signalValue,
//         ElectricWireEnum animation
//     )
//     {
//         int rotorIndex = GetRotorIndex(animation);

//         RotorMasterScript rotorMaster =
//             GameManagerScript.Instance.ReturnRotor(rotorIndex);

//         if (rotorMaster == null || rotorMaster.rotorScript == null)
//         {
//             Debug.LogError(
//                 $"POIUY ERROR: Could not find Rotor {rotorIndex}"
//             );

//             return -1;
//         }

//         int rotorValue = rotorMaster.rotorScript.rotorValue;

//         int rotationOffset = rotorValue - 1;

//         int physicalIndex = (signalValue + rotationOffset) % 26;

//         return physicalIndex;

//         // Convert the electrical signal position into
//         // the physical holder position.
//         // int offset = rotorValue - 1;

//         // bool reverse = IsReverse(animation);

//         // int physicalIndex;

//         // if (!reverse)
//         // {
//         //     physicalIndex = Mod26(signalValue + offset);
//         // }
//         // else
//         // {
//         //     physicalIndex = Mod26(signalValue + offset);
//         // }

//         // Debug.Log(
//         //     $"POIUY PHYSICAL INDEX | " +
//         //     $"Rotor: {rotorIndex} | " +
//         //     $"Signal: {signalValue} | " +
//         //     $"Rotor Value: {rotorValue} | " +
//         //     $"Offset: {offset} | " +
//         //     $"Reverse: {reverse} | " +
//         //     $"Physical Index: {physicalIndex}"
//         // );

//         // return physicalIndex;
//     }

//     // --------------------------------------------------
//     // FIND PHYSICALLY ALIGNED HOLDER
//     // --------------------------------------------------

//     private int FindClosestHolder(
//         Transform previousHolder,
//         Transform nextContainer
//     )
//     {
//         if (previousHolder == null || nextContainer == null)
//             return -1;

//         float closestDistance = float.MaxValue;
//         int closestIndex = -1;

//         // Only compare Y and Z.
//         // The rotors are separated along the X axis.

//         Vector2 previousPosition = new Vector2(
//             previousHolder.position.y,
//             previousHolder.position.z
//         );

//         for (int i = 0; i < nextContainer.childCount; i++)
//         {
//             Transform candidate = nextContainer.GetChild(i);

//             Vector2 candidatePosition = new Vector2(
//                 candidate.position.y,
//                 candidate.position.z
//             );

//             float distance = Vector2.Distance(
//                 previousPosition,
//                 candidatePosition
//             );

//             if (distance < closestDistance)
//             {
//                 closestDistance = distance;
//                 closestIndex = i;
//             }
//         }

//         Debug.Log(
//             $"POIUY ALIGNMENT | " +
//             $"Previous Holder: {previousHolder.name} | " +
//             $"Previous YZ: {previousPosition} | " +
//             $"Next Holder: {closestIndex} | " +
//             $"Distance: {closestDistance:F6}"
//         );

//         return closestIndex;
//     }

//     private int Mod26(int value)
//     {
//         return (value % 26 + 26) % 26;
//     }

//     // --------------------------------------------------
//     // TURN ON INDIVIDUAL ROPES
//     // --------------------------------------------------

//     private RopeElectricityWire LightAnimationOn(
//         ElectricWireEnum animation,
//         int wireIndex
//     )
//     {
//         int rotorIndex = GetRotorIndex(animation);

//         GameObject rotorObject =
//             GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

//         RotorCableAssignerScript assigner =
//             rotorObject.GetComponent<RotorCableAssignerScript>();

//         if (assigner == null)
//             return null;

//         bool reverse = IsReverse(animation);

//         Debug.Log(
//             $"POIUY LIGHT UP | Rotor: {rotorIndex} | " +
//             $"Wire: {wireIndex} | Reverse: {reverse}"
//         );

//         RopeElectricityWire rope =
//             assigner.LightUpRotor(wireIndex, reverse);

//         if (ElectricityController.Instance != null)
//             ElectricityController.Instance.currentRope = rope;

//         return rope;
//     }

//     // --------------------------------------------------
//     // TURN OFF INDIVIDUAL ROPES
//     // --------------------------------------------------

//     private RopeElectricityWire LightAnimationOff(
//         ElectricWireEnum animation
//     )
//     {
//         int rotorIndex = GetRotorIndex(animation);

//         GameObject rotorObject =
//             GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

//         RotorCableAssignerScript assigner =
//             rotorObject.GetComponent<RotorCableAssignerScript>();

//         if (assigner == null)
//             return null;

//         RopeElectricityWire rope = assigner.TurnOffRotor();

//         if (ElectricityController.Instance != null)
//             ElectricityController.Instance.currentRope = rope;

//         return rope;
//     }

//     // --------------------------------------------------
//     // ROTOR IDENTIFICATION
//     // --------------------------------------------------

//     private int GetRotorIndex(ElectricWireEnum animation)
//     {
//         switch (animation)
//         {
//             case ElectricWireEnum.Rotor1:
//             case ElectricWireEnum.Rotor1Reverse:
//                 return 1;

//             case ElectricWireEnum.Rotor2:
//             case ElectricWireEnum.Rotor2Reverse:
//                 return 2;

//             case ElectricWireEnum.Rotor3:
//             case ElectricWireEnum.Rotor3Reverse:
//                 return 3;

//             default:
//                 Debug.LogError(
//                     $"POIUY ERROR: Unknown animation {animation}"
//                 );
//                 return -1;
//         }
//     }

//     private bool IsReverse(ElectricWireEnum animation)
//     {
//         return animation == ElectricWireEnum.Rotor1Reverse ||
//                animation == ElectricWireEnum.Rotor2Reverse ||
//                animation == ElectricWireEnum.Rotor3Reverse;
//     }

//     private bool IsRotorAnimation(ElectricWireEnum animation)
//     {
//         return Array.IndexOf(
//             rotorAnimationArray,
//             animation
//         ) >= 0;
//     }

//     // --------------------------------------------------
//     // ROTOR REFERENCES AND FADING
//     // --------------------------------------------------

//     private void GetCurrentRotor()
//     {
//         rotorLeft =
//             GameManagerScript.Instance.ReturnRotor(3).gameObject;

//         rotorMiddle =
//             GameManagerScript.Instance.ReturnRotor(2).gameObject;

//         rotorRight =
//             GameManagerScript.Instance.ReturnRotor(1).gameObject;
//     }

//     private void FadeRotors(float duration)
//     {
//         if (rotorLeft != null)
//             ObjectFadeManager.FadeObject(rotorLeft, duration);

//         if (rotorMiddle != null)
//             ObjectFadeManager.FadeObject(rotorMiddle, duration);

//         if (rotorRight != null)
//             ObjectFadeManager.FadeObject(rotorRight, duration);
//     }

//     private void FadeInRotors(float duration)
//     {
//         if (rotorLeft != null)
//             ObjectFadeManager.FadeInObject(rotorLeft, duration);

//         if (rotorMiddle != null)
//             ObjectFadeManager.FadeInObject(rotorMiddle, duration);

//         if (rotorRight != null)
//             ObjectFadeManager.FadeInObject(rotorRight, duration);
//     }
// }



using System;
using System.Collections.Generic;
using UnityEngine;

public class ShowRotorElectricityScript : MonoBehaviour
{
    public static ShowRotorElectricityScript Instance;

    private GameObject rotorLeft;
    private GameObject rotorMiddle;
    private GameObject rotorRight;

    [Header("Reflector")]
    [SerializeField] private ReflectorScript reflector;

    [Header("Animation Settings")]
    public float timeToFade = 1f;

    private readonly List<ElectricWireEnum> enumList =
        new List<ElectricWireEnum>();

    private readonly List<int> wireIndexList =
        new List<int>();

    // Stores whether each wire needs to animate in reverse.
    private readonly List<bool> wireReverseList =
        new List<bool>();

    private RopeElectricityWire currentRope;

    private bool startCurrent;
    private bool stopCurrent;
    private bool stopRequested;
    private bool waitingForStop;

    private int startIndex;
    private int stopIndex;

    private readonly ElectricWireEnum[] rotorAnimationArray =
    {
        ElectricWireEnum.Rotor1,
        ElectricWireEnum.Rotor2,
        ElectricWireEnum.Rotor3,
        ElectricWireEnum.Reflector,
        ElectricWireEnum.Rotor3Reverse,
        ElectricWireEnum.Rotor2Reverse,
        ElectricWireEnum.Rotor1Reverse
    };

    // --------------------------------------------------
    // INITIALISATION
    // --------------------------------------------------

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
        // Find the reflector automatically if it hasn't
        // been assigned in the Inspector.
        if (reflector == null)
            reflector = FindObjectOfType<ReflectorScript>();
    }

    private void Update()
    {
        if (startCurrent)
            UpdateStartAnimation();
        else if (stopCurrent)
            UpdateStopAnimation();
    }

    // --------------------------------------------------
    // START ELECTRIC CURRENT
    // --------------------------------------------------

    public void StartElectricCurrent(char keyPressed)
    {
        if (startCurrent || stopCurrent)
            return;

        keyPressed = char.ToUpperInvariant(keyPressed);

        if (keyPressed < 'A' || keyPressed > 'Z')
            return;

        GetCurrentRotor();

        if (reflector == null)
            reflector = FindObjectOfType<ReflectorScript>();

        if (reflector == null)
        {
            Debug.LogError("POIUY ERROR: Could not find ReflectorScript.");
            return;
        }

        enumList.Clear();
        wireIndexList.Clear();
        wireReverseList.Clear();

        currentRope = null;

        startIndex = 0;
        stopIndex = 0;

        stopRequested = false;
        waitingForStop = false;

        FadeRotors(timeToFade);

        int inputValue = keyPressed - 'A';

        var (enums, ints) =
            GameManagerScript.Instance.ReturnEncryptedPath(inputValue);

        // Build the complete physical wire sequence.
        bool hasReachedReflector = false;

        for (int i = 0; i < enums.Count; i++)
        {
            ElectricWireEnum animation = enums[i];

            if (!IsRotorAnimation(animation))
            {
                if (animation == ElectricWireEnum.Reflector)
                {
                    hasReachedReflector = true;
                }

                continue;
            }

            if (i <= 0 || i >= ints.Count)
            {
                Debug.LogError(
                    $"POIUY ERROR: Cannot determine signal for {animation}"
                );

                return;
            }

            // The previous integer is the input to this stage.
            int signalValue = ints[i - 1];

            int wireIndex;
            bool reverse;

            // REFLECTOR
            if (animation == ElectricWireEnum.Reflector)
            {
                wireIndex = CalculateReflectorWireIndex(
                    signalValue,
                    out reverse
                );
            }
            // NORMAL ROTORS
            else
            {
                wireIndex = CalculatePhysicalWireIndex(
                    signalValue,
                    animation
                );

                reverse = IsReverse(animation);
            }

            if (wireIndex < 0)
            {
                Debug.LogError(
                    $"POIUY ERROR: Could not calculate wire index for {animation}"
                );

                return;
            }

            enumList.Add(animation);
            wireIndexList.Add(wireIndex);
            wireReverseList.Add(reverse);

            Debug.Log(
                $"POIUY PATH | {animation} | " +
                $"Signal: {signalValue} | " +
                $"Physical Wire: {wireIndex} | " +
                $"Reverse: {reverse} | " +
                $"Reverse Journey: {hasReachedReflector}"
            );

            if (animation == ElectricWireEnum.Reflector)
                hasReachedReflector = true;
        }

        if (enumList.Count == 0)
            return;

        startCurrent = true;
        stopCurrent = false;

        Debug.Log("POIUY STARTING ELECTRIC CURRENT");
    }

    // --------------------------------------------------
    // START ANIMATION
    // --------------------------------------------------

    private void UpdateStartAnimation()
    {
        if (currentRope != null && !currentRope.IsOn)
            return;

        if (startIndex >= enumList.Count)
        {
            startCurrent = false;
            currentRope = null;

            Debug.Log("POIUY ALL WIRES ACTIVATED");

            if (stopRequested)
                BeginStopAnimation();

            return;
        }

        currentRope = LightAnimationOn(
            enumList[startIndex],
            wireIndexList[startIndex],
            wireReverseList[startIndex]
        );

        startIndex++;
    }

    // --------------------------------------------------
    // STOP ELECTRIC CURRENT
    // --------------------------------------------------

    public void StopElectricCurrent()
    {
        if (stopCurrent || stopRequested)
            return;

        if (!startCurrent && enumList.Count == 0)
            return;

        stopRequested = true;

        GetCurrentRotor();
        FadeInRotors(timeToFade + 5f);

        if (!startCurrent)
            BeginStopAnimation();
    }

    private void BeginStopAnimation()
    {
        startCurrent = false;
        stopCurrent = true;

        stopIndex = 0;
        waitingForStop = false;

        currentRope = null;

        Debug.Log("POIUY STARTING WIRE SHUTDOWN");
    }

    private void UpdateStopAnimation()
    {
        if (stopIndex >= enumList.Count)
        {
            stopCurrent = false;
            stopRequested = false;

            enumList.Clear();
            wireIndexList.Clear();
            wireReverseList.Clear();

            currentRope = null;

            Debug.Log("POIUY ALL WIRES DEACTIVATED");
            return;
        }

        if (!waitingForStop)
        {
            currentRope = LightAnimationOff(
                enumList[stopIndex]
            );

            waitingForStop = true;

            if (currentRope == null)
            {
                stopIndex++;
                waitingForStop = false;
            }

            return;
        }

        if (currentRope != null && !currentRope.IsOff)
            return;

        if (currentRope != null)
            currentRope.gameObject.SetActive(false);

        currentRope = null;

        stopIndex++;
        waitingForStop = false;
    }

    // --------------------------------------------------
    // ROTOR PHYSICAL WIRE INDEX
    // --------------------------------------------------

    private int CalculatePhysicalWireIndex(
        int signalValue,
        ElectricWireEnum animation
    )
    {
        int rotorIndex = GetRotorIndex(animation);

        RotorMasterScript rotorMaster =
            GameManagerScript.Instance.ReturnRotor(rotorIndex);

        if (rotorMaster == null || rotorMaster.rotorScript == null)
        {
            Debug.LogError(
                $"POIUY ERROR: Could not find Rotor {rotorIndex}"
            );

            return -1;
        }

        int rotorValue = rotorMaster.rotorScript.rotorValue;

        int rotationOffset = rotorValue - 1;

        // Convert the fixed electrical contact into the
        // physical holder currently occupying that position.
        int physicalIndex = Mod26(
            signalValue + rotationOffset
        );

        return physicalIndex;
    }

    // --------------------------------------------------
    // REFLECTOR PHYSICAL WIRE INDEX
    // --------------------------------------------------

    private int CalculateReflectorWireIndex(
        int signalValue,
        out bool reverse
    )
    {
        reverse = false;

        if (reflector == null)
        {
            Debug.LogError(
                "POIUY ERROR: Reflector reference is missing."
            );

            return -1;
        }

        string cipherKey = reflector.cipherKey.Trim().ToUpper();

        if (cipherKey.Length != 13)
        {
            Debug.LogError(
                $"POIUY ERROR: Invalid reflector cipher key length: {cipherKey.Length}"
            );

            return -1;
        }

        // Each reflector wire connects two letters.
        // For example, with YRUHQSLDPXNGO:
        //
        // Wire 0: A <-> Y
        // Wire 1: B <-> R
        // Wire 2: C <-> U
        //
        // Find which wire contains the incoming signal.

        for (int i = 0; i < 13; i++)
        {
            int mappedIndex = cipherKey[i] - 'A';

            // Electricity enters through the first endpoint.
            if (signalValue == i)
            {
                reverse = false;

                Debug.Log(
                    $"POIUY REFLECTOR | Wire: {i} | " +
                    $"Entry: {(char)('A' + signalValue)} | " +
                    $"Direction: Forward"
                );

                return i;
            }

            // Electricity enters through the second endpoint.
            if (signalValue == mappedIndex)
            {
                reverse = true;

                Debug.Log(
                    $"POIUY REFLECTOR | Wire: {i} | " +
                    $"Entry: {(char)('A' + signalValue)} | " +
                    $"Direction: Reverse"
                );

                return i;
            }
        }

        Debug.LogError(
            $"POIUY ERROR: No reflector wire found for signal {signalValue}"
        );

        return -1;
    }

    private int Mod26(int value)
    {
        return (value % 26 + 26) % 26;
    }

    // --------------------------------------------------
    // TURN ON INDIVIDUAL ROPES
    // --------------------------------------------------

    private RopeElectricityWire LightAnimationOn(
        ElectricWireEnum animation,
        int wireIndex,
        bool reverse
    )
    {
        // REFLECTOR
        if (animation == ElectricWireEnum.Reflector)
        {
            if (reflector == null)
                return null;

            Debug.Log(
                $"POIUY LIGHT UP | Reflector | " +
                $"Wire: {wireIndex} | Reverse: {reverse}"
            );

            RopeElectricityWire reflectorRope =
                reflector.LightUpRotor(wireIndex, reverse);

            if (ElectricityController.Instance != null)
                ElectricityController.Instance.currentRope = reflectorRope;

            return reflectorRope;
        }

        // NORMAL ROTORS
        int rotorIndex = GetRotorIndex(animation);

        GameObject rotorObject =
            GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

        RotorCableAssignerScript assigner =
            rotorObject.GetComponent<RotorCableAssignerScript>();

        if (assigner == null)
            return null;

        Debug.Log(
            $"POIUY LIGHT UP | Rotor: {rotorIndex} | " +
            $"Wire: {wireIndex} | Reverse: {reverse}"
        );

        RopeElectricityWire rope =
            assigner.LightUpRotor(wireIndex, reverse);

        if (ElectricityController.Instance != null)
            ElectricityController.Instance.currentRope = rope;

        return rope;
    }

    // --------------------------------------------------
    // TURN OFF INDIVIDUAL ROPES
    // --------------------------------------------------

    private RopeElectricityWire LightAnimationOff(
        ElectricWireEnum animation
    )
    {
        // REFLECTOR
        if (animation == ElectricWireEnum.Reflector)
        {
            if (reflector == null)
                return null;

            RopeElectricityWire reflectorRope =
                reflector.TurnOffRotor();

            if (ElectricityController.Instance != null)
                ElectricityController.Instance.currentRope = reflectorRope;

            return reflectorRope;
        }

        // NORMAL ROTORS
        int rotorIndex = GetRotorIndex(animation);

        GameObject rotorObject =
            GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

        RotorCableAssignerScript assigner =
            rotorObject.GetComponent<RotorCableAssignerScript>();

        if (assigner == null)
            return null;

        RopeElectricityWire rope = assigner.TurnOffRotor();

        if (ElectricityController.Instance != null)
            ElectricityController.Instance.currentRope = rope;

        return rope;
    }

    // --------------------------------------------------
    // ROTOR IDENTIFICATION
    // --------------------------------------------------

    private int GetRotorIndex(ElectricWireEnum animation)
    {
        switch (animation)
        {
            case ElectricWireEnum.Rotor1:
            case ElectricWireEnum.Rotor1Reverse:
                return 1;

            case ElectricWireEnum.Rotor2:
            case ElectricWireEnum.Rotor2Reverse:
                return 2;

            case ElectricWireEnum.Rotor3:
            case ElectricWireEnum.Rotor3Reverse:
                return 3;

            default:
                Debug.LogError(
                    $"POIUY ERROR: Unknown rotor animation {animation}"
                );

                return -1;
        }
    }

    private bool IsReverse(ElectricWireEnum animation)
    {
        return animation == ElectricWireEnum.Rotor1Reverse ||
               animation == ElectricWireEnum.Rotor2Reverse ||
               animation == ElectricWireEnum.Rotor3Reverse;
    }

    private bool IsRotorAnimation(ElectricWireEnum animation)
    {
        return Array.IndexOf(
            rotorAnimationArray,
            animation
        ) >= 0;
    }

    // --------------------------------------------------
    // ROTOR REFERENCES AND FADING
    // --------------------------------------------------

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
            ObjectFadeManager.FadeObject(rotorLeft, duration);

        if (rotorMiddle != null)
            ObjectFadeManager.FadeObject(rotorMiddle, duration);

        if (rotorRight != null)
            ObjectFadeManager.FadeObject(rotorRight, duration);
    }

    private void FadeInRotors(float duration)
    {
        if (rotorLeft != null)
            ObjectFadeManager.FadeInObject(rotorLeft, duration);

        if (rotorMiddle != null)
            ObjectFadeManager.FadeInObject(rotorMiddle, duration);

        if (rotorRight != null)
            ObjectFadeManager.FadeInObject(rotorRight, duration);
    }
}
