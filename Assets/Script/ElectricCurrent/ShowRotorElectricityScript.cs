// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using System.Linq;
// using Unity.VisualScripting;
// using System.Security.Cryptography;

// public class ShowRotorElectricityScript : MonoBehaviour
// {
//     public static ShowRotorElectricityScript Instance;
//     private GameObject rotorLeft;
//     private GameObject rotorMiddle;
//     private GameObject rotorRight;

//     public float timeToFade = 1f;

//     private ElectricWireEnum[] rotorAnimationArray = {ElectricWireEnum.Rotor1, ElectricWireEnum.Rotor2, ElectricWireEnum.Rotor3, ElectricWireEnum.Rotor3Reverse, ElectricWireEnum.Rotor2Reverse, ElectricWireEnum.Rotor1Reverse};
//     private List<ElectricWireEnum> EnumList= new List<ElectricWireEnum>();
//     private List<int> intList = new List<int>();

//     private RopeElectricityWire currentRope;
//     private bool startCurrent = false;
//     private int startIndex = 0;
//     private bool stopCurrent = false;
//     private int stopIndex = 0;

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

//     void Update()
//     {
//         if (startCurrent)
//         {
//             if (startIndex >= intList.Count) 
//             {
//                 startCurrent = false;
//                 return;
//             }
//             if (currentRope != null && !currentRope.IsOn) return;
//             // print($"QWERTY {EnumList[startIndex]} {intList[startIndex]}");
//             LightAnimationOn(EnumList[startIndex], intList[startIndex]);
//             startIndex++;
//         }
//         else if (stopCurrent)
//         {
//             if (stopIndex >= intList.Count)
//             {
//                 stopCurrent = false;
//                 NewRopeState(false);
//                 return;
//             }
//             if (currentRope != null &&  !currentRope.IsOff) return;
//             LightAnimationOff(EnumList[stopIndex]);
//         }
//     }



//     public void StartElectricCurrent(char KeyPressed)
//     {
//         print("QWERTY HERE");
//         GetCurrentRotor();
//         EnumList.Clear();
//         // intList.Clear();
//         ObjectFadeManager.FadeObject(rotorLeft, timeToFade);
//         ObjectFadeManager.FadeObject(rotorMiddle, timeToFade);
//         ObjectFadeManager.FadeObject(rotorRight, timeToFade);
//         int index = KeyPressed - 'A';
//         var (Enums, Ints) = GameManagerScript.Instance.ReturnEncryptedPath(index);
//         int temp = 0;

//         for (int i = 0; i < Enums.Count; i++)
//         {
//             print($"ASDF {Enums[i]} {Ints[i]}");
//             if (rotorAnimationArray.Contains(Enums[i]))
//             {
//                 EnumList.Add(Enums[i]);
//                 if (intList.Count == 0)
//                 {
//                     GetNextValue(Ints[i-1], Enums[i]);
//                 }
//                 else
//                 {
//                     GetNextValue(intList[intList.Count - 1], Enums[i]);
//                 }
//                 // intList.Add(Ints[i-1]);
//                 print($"QWERTY {temp} {EnumList.Count} {intList.Count}");
//                 print($"QWERTY {EnumList[temp]}");
//                 print($"QWERTY {intList[temp]}");
//                 temp++;
//             }
//         }
//         print("QWERTY Finished");

//         NewRopeState(true);
//         startCurrent = true;
//         startIndex = 0;
//         stopCurrent = false;

//     }

//     public void StopElectricCurrent()
//     {
//         stopCurrent = true;
//         stopIndex = 0;
//         startCurrent = false;

//         GetCurrentRotor();
//         ObjectFadeManager.FadeObject(rotorLeft, timeToFade+5);
//         ObjectFadeManager.FadeObject(rotorMiddle, timeToFade+5);
//         ObjectFadeManager.FadeObject(rotorRight, timeToFade+5);

//     }

//     private void NewRopeState(bool newState)
//     {
//         foreach (ElectricWireEnum nextAnimation in EnumList)
//         {

//             int rotorIndex = 1;

//             if (nextAnimation == ElectricWireEnum.Rotor1 || nextAnimation == ElectricWireEnum.Rotor1Reverse) rotorIndex = 1;
//             else if (nextAnimation == ElectricWireEnum.Rotor2 || nextAnimation == ElectricWireEnum.Rotor2Reverse) rotorIndex = 2;
//             else if (nextAnimation == ElectricWireEnum.Rotor3 || nextAnimation == ElectricWireEnum.Rotor3Reverse) rotorIndex = 3;

//             GameManagerScript.Instance.ReturnRotor(rotorIndex).GetComponent<RotorCableAssignerScript>().ChangeSpecificRopesEnabled(rotorIndex, newState);
//         }
//     }
    
//     private RopeElectricityWire LightAnimationOn(ElectricWireEnum nextAnimation, int wireAnimationIndex)
//     {
//         int rotorIndex = 1;
//         bool reverse = false;
//         RotorCableAssignerScript rotor;

//         if (nextAnimation == ElectricWireEnum.Rotor1) rotorIndex = 1;
//         else if (nextAnimation == ElectricWireEnum.Rotor2) rotorIndex = 2;
//         else if (nextAnimation == ElectricWireEnum.Rotor3) rotorIndex = 3;

//         if (nextAnimation == ElectricWireEnum.Rotor1Reverse) { rotorIndex = 1; reverse = true; }
//         else if (nextAnimation == ElectricWireEnum.Rotor2Reverse) { rotorIndex = 2; reverse = true; }
//         else if (nextAnimation == ElectricWireEnum.Rotor3Reverse) { rotorIndex = 3; reverse = true; }

//         // Debug.Log($"[{gameObject.name}] RotorAnimation(): Enum={nextAnimation}, RotorIndex={rotorIndex}, Reverse={reverse}");

//         rotor = GameManagerScript.Instance.ReturnRotor(rotorIndex).GetComponent<RotorCableAssignerScript>();
//         print("RUNNING WIRE ANIMATION");
//         wireAnimationIndex = CalculateIndexOffset(wireAnimationIndex, rotorIndex);
//         ElectricityController.Instance.currentRope = rotor.LightUpRotor(wireAnimationIndex, reverse);
//         currentRope = ElectricityController.Instance.currentRope;
//         return currentRope;
//     }

//     private int CalculateIndexOffset(int currentIndex, int rotorIndex)
//     {
//         if (rotorIndex == 1) return currentIndex;
//         if (rotorIndex == 2) 
//         {
//             int prevIndex = currentIndex;
//             int rightPlace = rotorRight.GetComponent<RotorScript>().rotorValue;
//             int middlePlace = rotorMiddle.GetComponent<RotorScript>().rotorValue;

//             currentIndex = prevIndex - (rightPlace + middlePlace);

//             Debug.Log($"QWERTY Index: {prevIndex} -> {currentIndex} | Right: {rightPlace} | Middle: {middlePlace}");

//             // currentIndex = currentIndex - rotorRight.GetComponent<RotorScript>().rotorValue + rotorMiddle.GetComponent<RotorScript>().rotorValue;
//             return SafeMod(currentIndex, 26);
//         }
//         return currentIndex;
//     }

//     private int SafeMod(int n, int m)
//     {
//         return (n % m + m) % m;
//     }

//     public RopeElectricityWire LightAnimationOff(ElectricWireEnum nextAnimation)
//     {
//         int rotorIndex = 1;
//         RotorCableAssignerScript rotor;

//         if (nextAnimation == ElectricWireEnum.Rotor1) rotorIndex = 1;
//         else if (nextAnimation == ElectricWireEnum.Rotor2) rotorIndex = 2;
//         else if (nextAnimation == ElectricWireEnum.Rotor3) rotorIndex = 3;

//         if (nextAnimation == ElectricWireEnum.Rotor1Reverse) rotorIndex = 1;
//         else if (nextAnimation == ElectricWireEnum.Rotor2Reverse) rotorIndex = 2;
//         else if (nextAnimation == ElectricWireEnum.Rotor3Reverse) rotorIndex = 3;

//         // Debug.Log($"[{gameObject.name}] RotorAnimationOff(): Enum={nextAnimation}, RotorIndex={rotorIndex}");

//         rotor = GameManagerScript.Instance.ReturnRotor(rotorIndex).GetComponent<RotorCableAssignerScript>();
//         ElectricityController.Instance.currentRope = rotor.TurnOffRotor();
//         currentRope = ElectricityController.Instance.currentRope;
//         return currentRope;
//     }

//     private void GetCurrentRotor()
//     {
//         rotorLeft   = GameManagerScript.Instance.ReturnRotor(3).gameObject;
//         rotorMiddle = GameManagerScript.Instance.ReturnRotor(2).gameObject;
//         rotorRight  = GameManagerScript.Instance.ReturnRotor(1).gameObject;
//     }

//     private void GetNextValue(int startingValue, ElectricWireEnum nextAnimation)
//     {
//         GameObject rotor = rotorRight;
//         if (nextAnimation == ElectricWireEnum.Rotor1 || nextAnimation == ElectricWireEnum.Rotor1Reverse) rotor = rotorRight;
//         else if (nextAnimation == ElectricWireEnum.Rotor2 || nextAnimation == ElectricWireEnum.Rotor2Reverse) rotor = rotorMiddle;
//         else if (nextAnimation == ElectricWireEnum.Rotor3 || nextAnimation == ElectricWireEnum.Rotor3Reverse) rotor = rotorLeft;

//         string cipherKey = rotor.GetComponent<RotorCableAssignerScript>().cipherKey;

//         intList.Add(FindNextValue(startingValue, cipherKey));

//     }

//     private int FindNextValue(int startingValue, string cipherKey)
//     {
//         // string cipherKey = rotor.GetComponent<RotorCableAssignerScript>().cipherKey;
//         print($"FROM {startingValue} TO {cipherKey[startingValue] - 'A'}");
//         return cipherKey[startingValue] - 'A';
//     }

// }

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

//     private readonly ElectricWireEnum[] rotorAnimationArray =
//     {
//         ElectricWireEnum.Rotor1,
//         ElectricWireEnum.Rotor2,
//         ElectricWireEnum.Rotor3,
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
//         {
//             UpdateStartAnimation();
//         }
//         else if (stopCurrent)
//         {
//             UpdateStopAnimation();
//         }
//     }

//     // --------------------------------------------------
//     // STARTING THE ELECTRIC CURRENT
//     // --------------------------------------------------

//     public void StartElectricCurrent(char keyPressed)
//     {
//         if (startCurrent || stopCurrent)
//         {
//             Debug.LogWarning(
//                 "[ShowRotorElectricity] An animation is already running."
//             );
//             return;
//         }

//         keyPressed = char.ToUpperInvariant(keyPressed);

//         if (keyPressed < 'A' || keyPressed > 'Z')
//         {
//             Debug.LogError("[ShowRotorElectricity] Invalid key pressed.");
//             return;
//         }

//         GetCurrentRotor();

//         enumList.Clear();
//         wireIndexList.Clear();

//         currentRope = null;

//         startIndex = 0;
//         stopIndex = 0;

//         stopRequested = false;
//         waitingForStop = false;

//         // Fade the three rotors into view.
//         FadeRotors(timeToFade);

//         int inputValue = keyPressed - 'A';

//         var (enums, ints) =
//             GameManagerScript.Instance.ReturnEncryptedPath(inputValue);

//         // Build the animation sequence using the actual
//         // signal values calculated by GameManagerScript.
//         previousExitHolder = null;
//         for (int i = 0; i < enums.Count; i++)
//         {
//             ElectricWireEnum nextAnimation = enums[i];

//             if (!IsRotorAnimation(nextAnimation))
//                 continue;

//             // The signal entering this rotor is the previous
//             // value in the encrypted path.
//             if (i <= 0 || i - 1 >= ints.Count)
//             {
//                 Debug.LogError(
//                     $"[ShowRotorElectricity] Invalid encrypted path index: {i}."
//                 );

//                 enumList.Clear();
//                 wireIndexList.Clear();
//                 return;
//             }

//             int signalValue = ints[i - 1];

//             int wireIndex = CalculatePhysicalWireIndex(
//                 signalValue,
//                 nextAnimation
//             );

//             DebugWireConnection(
//                 nextAnimation,
//                 wireIndex,
//                 signalValue,
//                 ints[i]
//             );

//             if (wireIndex < 0 || wireIndex >= 26)
//             {
//                 Debug.LogError(
//                     $"[ShowRotorElectricity] Invalid physical wire index: {wireIndex}."
//                 );

//                 enumList.Clear();
//                 wireIndexList.Clear();
//                 return;
//             }

//             enumList.Add(nextAnimation);
//             wireIndexList.Add(wireIndex);

//             Debug.Log(
//                 $"[ShowRotorElectricity] {nextAnimation}: " +
//                 $"Signal {signalValue} -> Physical wire {wireIndex}"
//             );
//         }

//         if (enumList.Count == 0)
//         {
//             Debug.LogError(
//                 "[ShowRotorElectricity] No rotor animations were found in the encrypted path."
//             );
//             return;
//         }

//         startCurrent = true;
//         stopCurrent = false;

//         Debug.Log("[ShowRotorElectricity] Starting rotor animation.");
//     }

//     private void UpdateStartAnimation()
//     {
//         // Wait until the previous rope has finished lighting up.
//         if (currentRope != null && !currentRope.IsOn)
//             return;

//         // All ropes have been activated.
//         if (startIndex >= enumList.Count)
//         {
//             startCurrent = false;
//             currentRope = null;

//             Debug.Log("[ShowRotorElectricity] All rotor wires are on.");

//             // If a stop was requested while the wires were
//             // activating, begin stopping them now.
//             if (stopRequested)
//                 BeginStopAnimation();

//             return;
//         }

//         // Activate the next physical wire.
//         currentRope = LightAnimationOn(
//             enumList[startIndex],
//             wireIndexList[startIndex]
//         );

//         startIndex++;
//     }

//     // --------------------------------------------------
//     // STOPPING THE ELECTRIC CURRENT
//     // --------------------------------------------------

//     public void StopElectricCurrent()
//     {
//         if (stopCurrent || stopRequested)
//             return;

//         if (!startCurrent && enumList.Count == 0)
//             return;

//         stopRequested = true;

//         GetCurrentRotor();
//         FadeRotors(timeToFade + 5f);

//         // If the starting sequence has finished, stop immediately.
//         // Otherwise, UpdateStartAnimation will begin stopping
//         // once all the wires have finished activating.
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

//         Debug.Log("[ShowRotorElectricity] Starting wire shutdown.");
//     }

//     private void UpdateStopAnimation()
//     {
//         // Check whether all ropes have been switched off.
//         if (stopIndex >= enumList.Count)
//         {
//             stopCurrent = false;
//             stopRequested = false;
//             waitingForStop = false;

//             currentRope = null;

//             enumList.Clear();
//             wireIndexList.Clear();

//             Debug.Log("[ShowRotorElectricity] All rotor wires are off.");

//             return;
//         }

//         // Start switching off the next rope.
//         if (!waitingForStop)
//         {
//             currentRope = LightAnimationOff(enumList[stopIndex]);

//             waitingForStop = true;

//             // If no rope was returned, move on rather than
//             // getting stuck waiting for a nonexistent animation.
//             if (currentRope == null)
//             {
//                 stopIndex++;
//                 waitingForStop = false;
//             }

//             return;
//         }

//         // Wait until the current rope has completely switched off.
//         if (currentRope != null && !currentRope.IsOff)
//             return;

//         // Hide the rope after its animation has finished.
//         if (currentRope != null)
//             currentRope.gameObject.SetActive(false);

//         currentRope = null;

//         stopIndex++;
//         waitingForStop = false;
//     }

//     // --------------------------------------------------
//     // PHYSICAL WIRE INDEX CALCULATION
//     // --------------------------------------------------

    

// private int CalculatePhysicalWireIndex(
//     int signalValue,
//     ElectricWireEnum animation)
// {
//     int rotorIndex = GetRotorIndex(animation);

//     RotorScript rotor = GameManagerScript.Instance
//         .ReturnRotor(rotorIndex)
//         .GetComponent<RotorMasterScript>()
//         .rotorScript;

//     int offset = rotor.rotorValue - 1;

//     return (signalValue - offset + 26) % 26;
// }


// // private int CalculatePhysicalWireIndex(
// //     int signalValue,
// //     ElectricWireEnum animation
// // )
// // {
// //     int rotorIndex = GetRotorIndex(animation);

// //     GameObject rotorObject =
// //         GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

// //     RotorScript rotorScript =
// //         rotorObject.GetComponent<RotorScript>();

// //     RotorEncryptionScript encryptionScript =
// //         rotorObject.GetComponentInChildren<RotorEncryptionScript>(true);

// //     RotorCableAssignerScript assigner =
// //         rotorObject.GetComponent<RotorCableAssignerScript>();

// //     if (rotorScript == null ||
// //         encryptionScript == null ||
// //         assigner == null)
// //     {
// //         Debug.LogError(
// //             $"POIUY ERROR: Missing components on Rotor {rotorIndex}"
// //         );

// //         return -1;
// //     }

// //     bool reverse = IsReverse(animation);

// //     int originalIndex = encryptionScript.GetPhysicalWireIndex(
// //         signalValue,
// //         rotorScript.rotorValue,
// //         reverse
// //     );

// //     // Account for the physical rotation of the rotor.
// //     int rotorOffset = rotorScript.rotorValue - 1;

// //     int adjustedIndex = Mod26(originalIndex + rotorOffset);

// //     // Account for the physical connector layout.
// //     adjustedIndex = assigner.GetPhysicalIndex(adjustedIndex);

// //     Debug.Log(
// //         $"POIUY FINAL | Rotor: {rotorIndex} | " +
// //         $"Signal: {signalValue} | " +
// //         $"Rotor Value: {rotorScript.rotorValue} | " +
// //         $"Reverse: {reverse} | " +
// //         $"Original: {originalIndex} | " +
// //         $"Physical: {adjustedIndex}"
// //     );

// //     return adjustedIndex;
// // }

// private int Mod26(int value)
// {
//     return (value % 26 + 26) % 26;
// }


//     // --------------------------------------------------
//     // TURNING ON INDIVIDUAL ROPES
//     // --------------------------------------------------

//     private RopeElectricityWire LightAnimationOn(
//         ElectricWireEnum nextAnimation,
//         int wireIndex
//     )
//     {
//         int rotorIndex = GetRotorIndex(nextAnimation);

//         GameObject rotorObject =
//             GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

//         RotorCableAssignerScript rotor =
//             rotorObject.GetComponent<RotorCableAssignerScript>();

//         if (rotor == null)
//         {
//             Debug.LogError(
//                 $"[ShowRotorElectricity] RotorCableAssignerScript missing on rotor {rotorIndex}."
//             );
//             return null;
//         }

//         bool reverse = IsReverse(nextAnimation);

//         Debug.Log(
//             $"[ShowRotorElectricity] Lighting {nextAnimation}, " +
//             $"wire {wireIndex}, reverse: {reverse}"
//         );

//         RopeElectricityWire rope =
//             rotor.LightUpRotor(wireIndex, reverse);

//         ElectricityController.Instance.currentRope = rope;

//         return rope;
//     }

//     // --------------------------------------------------
//     // TURNING OFF INDIVIDUAL ROPES
//     // --------------------------------------------------

//     private RopeElectricityWire LightAnimationOff(
//         ElectricWireEnum nextAnimation
//     )
//     {
//         int rotorIndex = GetRotorIndex(nextAnimation);

//         GameObject rotorObject =
//             GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

//         RotorCableAssignerScript rotor =
//             rotorObject.GetComponent<RotorCableAssignerScript>();

//         if (rotor == null)
//         {
//             Debug.LogError(
//                 $"[ShowRotorElectricity] RotorCableAssignerScript missing on rotor {rotorIndex}."
//             );
//             return null;
//         }

//         RopeElectricityWire rope = rotor.TurnOffRotor();

//         ElectricityController.Instance.currentRope = rope;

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
//                     $"[ShowRotorElectricity] Unknown rotor animation: {animation}"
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
//         return System.Array.IndexOf(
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


//     ////
//     /// 
//     /// 
    
// private Transform previousExitHolder;
// private bool previousDirectionReverse;
// private void DebugWireConnection(
//     ElectricWireEnum animation,
//     int wireIndex,
//     int signalValue,
//     int outputValue
// )
// {
//     int rotorIndex = GetRotorIndex(animation);
//     bool reverse = IsReverse(animation);

//     GameObject rotorObject =
//         GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

//     RotorCableAssignerScript assigner =
//         rotorObject.GetComponent<RotorCableAssignerScript>();

//     string key = assigner.cipherKey;

//     int mappedIndex = reverse
//         ? key[wireIndex] - 'A'
//         : key[wireIndex] - 'A';

//     // Determine the actual entry and exit connectors.
//     Transform entryContainer = reverse
//         ? assigner.endHoldersContainer
//         : assigner.startHoldersContainer;

//     Transform exitContainer = reverse
//         ? assigner.startHoldersContainer
//         : assigner.endHoldersContainer;

//     int entryIndex = reverse ? mappedIndex : wireIndex;
//     int exitIndex = reverse ? wireIndex : mappedIndex;

//     Transform entryHolder = entryContainer.GetChild(entryIndex);
//     Transform exitHolder = exitContainer.GetChild(exitIndex);

//     Debug.Log(
//         $"POIUY ACTUAL | {animation} | " +
//         $"Entry Index: {entryIndex} | " +
//         $"Exit Index: {exitIndex} | " +
//         $"Entry Position: {entryHolder.position} | " +
//         $"Exit Position: {exitHolder.position}"
//     );

//     // Compare the previous rotor's exit against every possible
//     // entry connector on the current rotor.
//     if (previousExitHolder != null &&
//         previousDirectionReverse == reverse)
//     {
//         float closestDistance = float.MaxValue;
//         int closestIndex = -1;
//         Transform closestHolder = null;

//         for (int i = 0; i < entryContainer.childCount; i++)
//         {
//             Transform candidate = entryContainer.GetChild(i);

//             float distance = Vector3.Distance(
//                 previousExitHolder.position,
//                 candidate.position
//             );

//             if (distance < closestDistance)
//             {
//                 closestDistance = distance;
//                 closestIndex = i;
//                 closestHolder = candidate;
//             }
//         }

//         Debug.Log(
//             $"POIUY NEAREST | {animation} | " +
//             $"Expected Entry Index: {entryIndex} | " +
//             $"Closest Entry Index: {closestIndex} | " +
//             $"Distance: {closestDistance:F6} | " +
//             $"Previous Exit: {previousExitHolder.position} | " +
//             $"Closest Position: {closestHolder.position}"
//         );
//     }

//     previousExitHolder = exitHolder;
//     previousDirectionReverse = reverse;
// }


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

    [Header("Animation Settings")]
    public float timeToFade = 1f;

    private readonly List<ElectricWireEnum> enumList =
        new List<ElectricWireEnum>();

    private readonly List<int> wireIndexList =
        new List<int>();

    private RopeElectricityWire currentRope;

    private bool startCurrent;
    private bool stopCurrent;
    private bool stopRequested;
    private bool waitingForStop;

    private int startIndex;
    private int stopIndex;

    private Transform previousExitHolder;

    private readonly ElectricWireEnum[] rotorAnimationArray =
    {
        ElectricWireEnum.Rotor1,
        ElectricWireEnum.Rotor2,
        ElectricWireEnum.Rotor3,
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

        enumList.Clear();
        wireIndexList.Clear();

        currentRope = null;
        previousExitHolder = null;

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
                // The reflector marks the transition from forward
                // to reverse travel.
                if (animation == ElectricWireEnum.Reflector)
                {
                    hasReachedReflector = true;
                    previousExitHolder = null;
                }

                continue;
            }

            if (i <= 0 || i - 1 >= ints.Count)
            {
                Debug.LogError(
                    $"POIUY ERROR: Cannot determine signal for {animation}"
                );
                return;
            }

            int signalValue = ints[i - 1];

            int wireIndex = CalculatePhysicalWireIndex(
                signalValue,
                animation
            );

            if (wireIndex < 0 || wireIndex >= 26)
            {
                Debug.LogError(
                    $"POIUY ERROR: Invalid wire index {wireIndex}"
                );
                return;
            }

            enumList.Add(animation);
            wireIndexList.Add(wireIndex);

            Debug.Log(
                $"POIUY PATH | {animation} | " +
                $"Signal: {signalValue} | " +
                $"Physical Wire: {wireIndex} | " +
                $"Reverse Journey: {hasReachedReflector}"
            );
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
            wireIndexList[startIndex]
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
    // PHYSICAL WIRE INDEX CALCULATION
    // --------------------------------------------------

    private int CalculatePhysicalWireIndex(
        int signalValue,
        ElectricWireEnum animation
    )
    {
        int rotorIndex = GetRotorIndex(animation);
        bool reverse = IsReverse(animation);

        GameObject rotorObject =
            GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

        RotorCableAssignerScript assigner =
            rotorObject.GetComponent<RotorCableAssignerScript>();

        if (assigner == null)
        {
            Debug.LogError(
                $"POIUY ERROR: Missing cable assigner on rotor {rotorIndex}"
            );
            return -1;
        }

        Transform entryContainer = reverse
            ? assigner.endHoldersContainer
            : assigner.startHoldersContainer;

        Transform exitContainer = reverse
            ? assigner.startHoldersContainer
            : assigner.endHoldersContainer;

        if (entryContainer == null || exitContainer == null)
            return -1;

        int entryIndex;

        // The first rotor receives the original input signal.
        if (previousExitHolder == null)
        {
            entryIndex = Mod26(signalValue);
        }
        else
        {
            // Find the physically aligned holder on this rotor.
            entryIndex = FindClosestHolder(
                previousExitHolder,
                entryContainer
            );
        }

        if (entryIndex < 0)
            return -1;

        string cipherKey = assigner.cipherKey.ToUpper().Trim();

        if (cipherKey.Length != 26)
            return -1;

        int wireIndex;
        int exitIndex;

        if (!reverse)
        {
            // Forward:
            // Start holder -> matching cipher-key end holder.

            wireIndex = entryIndex;

            exitIndex = cipherKey[wireIndex] - 'A';
        }
        else
        {
            // Reverse:
            // End holder -> find the rope whose cipher output
            // corresponds to this entry holder.

            wireIndex = -1;

            for (int i = 0; i < 26; i++)
            {
                if (cipherKey[i] - 'A' == entryIndex)
                {
                    wireIndex = i;
                    break;
                }
            }

            if (wireIndex == -1)
                return -1;

            exitIndex = wireIndex;
        }

        if (exitIndex < 0 || exitIndex >= exitContainer.childCount)
            return -1;

        Transform actualEntry =
            entryContainer.GetChild(entryIndex);

        Transform actualExit =
            exitContainer.GetChild(exitIndex);

        // Save this exit so the next rotor can find
        // its physically aligned entry holder.
        previousExitHolder = actualExit;

        Debug.Log(
            $"POIUY CONNECTION | Rotor {rotorIndex} | " +
            $"Reverse: {reverse} | " +
            $"Entry: {entryIndex} | " +
            $"Wire: {wireIndex} | " +
            $"Exit: {exitIndex} | " +
            $"Entry Position: {actualEntry.position} | " +
            $"Exit Position: {actualExit.position}"
        );

        return wireIndex;
    }

    // --------------------------------------------------
    // FIND PHYSICALLY ALIGNED HOLDER
    // --------------------------------------------------

    private int FindClosestHolder(
        Transform previousHolder,
        Transform nextContainer
    )
    {
        if (previousHolder == null || nextContainer == null)
            return -1;

        float closestDistance = float.MaxValue;
        int closestIndex = -1;

        // Only compare Y and Z.
        // The rotors are separated along the X axis.

        Vector2 previousPosition = new Vector2(
            previousHolder.position.y,
            previousHolder.position.z
        );

        for (int i = 0; i < nextContainer.childCount; i++)
        {
            Transform candidate = nextContainer.GetChild(i);

            Vector2 candidatePosition = new Vector2(
                candidate.position.y,
                candidate.position.z
            );

            float distance = Vector2.Distance(
                previousPosition,
                candidatePosition
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        Debug.Log(
            $"POIUY ALIGNMENT | " +
            $"Previous Holder: {previousHolder.name} | " +
            $"Previous YZ: {previousPosition} | " +
            $"Next Holder: {closestIndex} | " +
            $"Distance: {closestDistance:F6}"
        );

        return closestIndex;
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
        int wireIndex
    )
    {
        int rotorIndex = GetRotorIndex(animation);

        GameObject rotorObject =
            GameManagerScript.Instance.ReturnRotor(rotorIndex).gameObject;

        RotorCableAssignerScript assigner =
            rotorObject.GetComponent<RotorCableAssignerScript>();

        if (assigner == null)
            return null;

        bool reverse = IsReverse(animation);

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
                    $"POIUY ERROR: Unknown animation {animation}"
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
