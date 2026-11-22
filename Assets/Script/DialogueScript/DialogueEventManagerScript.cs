using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Unity.VisualScripting;
using UnityEditor.MPE;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using System.Data.Common;
using UnityEngine.UI;

public class DialogueEventManagerScript : MonoBehaviour
{
    [Header("Enigma Machine")]
    public EnigmaMachineInteractableControllerScript enigmaMachine;

    // Stores the dialogue that should play next.
    private string nextDialogueKey;

    private DialogueManagerScript dialogueManagerScript;

    public Action nextFunction;

    public Action currentFunction;

    [SerializeField] VirtualCameraScript virtualCamera;

    void Awake()
    {
    }

    void TestingFunction()
    {
        AnimationHandlerScript.Instance.UpdateWoodenLidState();
    }

    void Start()
    {
        dialogueManagerScript = GetComponent<DialogueManagerScript>();
        // TEMP
        AddToQueue("Pause");
        currentFunction = P01_INTRO_001SETTING;
        // currentFunction = P10_ENCRYPT_EncryptingWordSetUp;
        // currentFunction = P08_DECRYPT_Closing;
        // comment
        nextFunction = currentFunction;
        currentFunction?.Invoke();
    }

    // Set the next dialogue manually.
    public void SetNextDialogue(string dialogueKey)
    {
        nextDialogueKey = dialogueKey;
    }

    // Get the next dialogue and clear it from the event manager.
    public string GetNextDialogue()
    {
        string dialogue = nextDialogueKey;
        nextDialogueKey = null;

        return dialogue;
    }


    public void MoveNextFunction()
    {
        currentFunction = nextFunction;
        nextFunction = null;
    }

    public void AddToQueue(string newDialogue)
    {
        dialogueManagerScript.dialogueQueue.Enqueue(newDialogue);
    }

    public void DisableAllEnigma()
    {
        enigmaMachine.DisableAllInteractable();
    }

    // ---------------------------------
    // DIALOGUE EVENTS
    // ---------------------------------

/// <Rule>
/// When going into a new function, it is not run until all the dialogue has finished loading
/// So to display dialogue -> interaction, the previous function needs to load the dialogue key
/// Like FirstInteraction calls power off dialogue, then after no more dialogue, move to camera movement function
/// New function diables all interactables
/// So the function needs to enable all the interactables which should be interactable
///     This means all the dialogue needs to finish before the machine can be interacted again. 
/// </summary>


    private void P01_INTRO_001SETTING()
    {
        enigmaMachine.EnableWoodenBox(true, false);
        // enigmaMachine.EnableBlackCover(false, false, true, false);
        // enigmaMachine.EnableKey(true, true, true, false);

        if (AnimationHandlerScript.Instance.ReturnWoodenLidState()) {
            AddToQueue("P01_INTRO_FirstInteraction1");
            AddToQueue("P01_INTRO_FirstInteraction2");
            nextFunction = P01_INTRO_FirstInteraction;
            dialogueManagerScript.newDialogue = true;
            print("MOVING TO INTERACTION");
        }
    }

    private void P01_INTRO_FirstInteraction()
    {
        enigmaMachine.EnableBlackCover(false, false, true, false);
        enigmaMachine.EnableKey(true, true, true, false);
        if (GameManagerScript.Instance.powerOn)
        {
            AddToQueue("P01_INTRO_PowerOn_RS1");
            AddToQueue("P01_INTRO_PowerOn_RS2");
            AddToQueue("Pause");
            enigmaMachine.EnableBlackCover(false, false, false, false);
            nextFunction = P01_INTRO_KeyPressing;
            dialogueManagerScript.newDialogue = true;
        } 
        else if (!KeyInputManagerScript.Instance.noKeyPressed)
        {
            AddToQueue("P01_INTRO_PowerOff_PS1");
            AddToQueue("P01_INTRO_PowerOff_PS2");
            enigmaMachine.EnableKey(false, false, false, false);
            nextFunction = P01_INTRO_PowerOff_PS;
            dialogueManagerScript.newDialogue = true;
        }
    } 

    private void P01_INTRO_PowerOff_PS()
    {
        enigmaMachine.EnableBlackCover(false, false, true, false);
        virtualCamera.ActivateCameraPowerKnob();
        if (dialogueManagerScript.clicked && GameManagerScript.Instance.powerOn) {
            AddToQueue("P01_INTRO_PowerOff_PS3");
            nextFunction = P01_INTRO_KeyPressing;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
        }
    }

    private void P01_INTRO_KeyPressing()
    {

        enigmaMachine.EnableKey(true, true, true, false);
        virtualCamera.ActivateCameraKeyBoard();
        if (!KeyInputManagerScript.Instance.noKeyPressed)
        {
            AddToQueue("P01_INTRO_KeyPress");
            enigmaMachine.EnableKey(false, false, false, false);
            AddToQueue("P02_TYPING_WriteWord");
            dialogueManagerScript.newDialogue = true;
            nextFunction = P02_TYPING_WriteWord;
        }
    }

/// Phase 2

    private bool MultipleLetterDown = false;
    private bool WrongLetterDown = false;
    private bool LetterClicked = false;

    private Queue<char> KLAPPEarray = new Queue<char> (new[] {'K', 'L', 'A', 'P', 'P', 'E'});
    public char lastLetter = ' ';
    private void P02_TYPING_WriteWord()
    {
        enigmaMachine.EnableKey(true, true, true, false);
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 1 && !MultipleLetterDown)
        {
            AddToQueue("P02_TYPING_TypingFast");
            MultipleLetterDown = true;
            dialogueManagerScript.cutInDialogue = true;
        }


        if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') != KLAPPEarray.Peek() && !LetterClicked)
        {

            if (!WrongLetterDown) {
                AddToQueue("P02_TYPING_WrongLetter");
                WrongLetterDown = true;
                dialogueManagerScript.cutInDialogue = true;
            }
            print($"{(char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') } and {KLAPPEarray.Peek()}");
        }
        else if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')  == KLAPPEarray.Peek() && !LetterClicked)
        {
            if (lastLetter == KLAPPEarray.Peek())
            {
                enigmaMachine.EnableSingleKey(lastLetter, true, true);
                lastLetter = KLAPPEarray.Dequeue();
                AddToQueue("P02_TYPING_CompleteAction1");
                AddToQueue("P02_TYPING_CompleteAction2");
                AddToQueue("Pause");
                dialogueManagerScript.newDialogue = true;
                nextFunction = P02_TYPING_LastLetter;
                return;
            }
            lastLetter = KLAPPEarray.Dequeue();
        }

        LetterClicked = KeyInputManagerScript.Instance.keyHeldDownList.Count > 0;

    }

    private void P02_TYPING_LastLetter()
    {
        enigmaMachine.EnableKey(true, true, true, false);
        enigmaMachine.EnableSingleKey(lastLetter, true, !dialogueManagerScript.clicked);
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1) print($"{(char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') } and {KLAPPEarray.Peek()}");

        if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') == KLAPPEarray.Peek())
        {
            print("MOVING TO LIFT LID");
            AddToQueue("P02_TYPING_CompleteAction3");
            AddToQueue("P03_MECHANISM_LiftLid1");
            AddToQueue("Pause");
            dialogueManagerScript.newDialogue = true;
            nextFunction = P03_MECHANISM_OpenBlackCover;
            
        }
    }

/// Phase 3 Looking Inside BlackCover
///      private void P03_MECHANISM_

    private void P03_MECHANISM_OpenBlackCover()
    {
        print("IN LIFT LID");
        enigmaMachine.EnableBlackCover(true, false, false, false);
        virtualCamera.ActivateCameraBlackCoverFlapHigh();
        if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
            AddToQueue("P03_MECHANISM_LiftLid2");
            dialogueManagerScript.newDialogue = true;
            nextFunction = P03_MECHANISM_PickRotorUp;
        }
    }

    private void P03_MECHANISM_PickRotorUp()
    {
        enigmaMachine.EnableRotors(true, true, true, false, false, false);
        if (PlayerPickUpScript.Instance.heldObject != null)
        {
            AddToQueue("P03_MECHANISM_PickingRotorUp");
            AddToQueue("Pause");
            dialogueManagerScript.newDialogue = true;
            nextFunction = P03_MECHANISM_OpeningRotor;
        }
    }

    private RotorInteractScript rotorPickedUp;
    private bool openedRotor = false;
    private void P03_MECHANISM_OpeningRotor()
    {
        enigmaMachine.EnableRotors(true, true, true, false, false, false);
        if (PlayerInteraction.Instance.currentInteractable != null && !openedRotor)
        {
            rotorPickedUp = PlayerInteraction.Instance.currentInteractable.gameObject.GetComponent<RotorInteractScript>();
            if (rotorPickedUp && rotorPickedUp.open)
            {
                rotorPickedUp.StoryModeLock = true;
                PlayerInteraction.Instance.storyModeLock = true;
                openedRotor = true;
                AddToQueue("P03_MECHANISM_OpeningRotor1");
                AddToQueue("P03_MECHANISM_OpeningRotor2");
                AddToQueue("P03_MECHANISM_OpeningRotor3");
                nextFunction = P03_MECHANISM_RatchetPrep;
                dialogueManagerScript.newDialogue = true;

            }
        }
    }

    private void P03_MECHANISM_RatchetPrep()
    {
        enigmaMachine.EnableWoodenBox(true, false);
        enigmaMachine.EnableBlackCover(true, false, false, false);
        enigmaMachine.EnableRotors(true, true, true, false, false, false);
        if (rotorPickedUp) rotorPickedUp.StoryModeLock = false;
        PlayerInteraction.Instance.storyModeLock = false;
        if (PlayerPickUpScript.Instance.heldObject == null)
        {
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            AddToQueue("P03_MECHANISM_RatchetPrep");
            AddToQueue("Pause");
            nextFunction = P03_MECHANISM_Ratchet;
            dialogueManagerScript.newDialogue = true;
        }
        print("In Ratchet Script");
    }

    [SerializeField] GameObject woodenBoxBack;
    [SerializeField] GameObject blackBoxBack;


    private int rachetMechanismIndex = 1;
    private bool keyPress2 = false;
    private void P03_MECHANISM_Ratchet()
    {
        // ObjectFader.FadeIn(woodenBoxBack);
        // ObjectFader.FadeIn(blackBoxBack);
        woodenBoxBack.SetActive(false);
        blackBoxBack.SetActive(false);
        virtualCamera.ActivateCameraRatchetAndPawl();
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 0 && rachetMechanismIndex == 2)
        {
            keyPress2 = true;
            print("PRESSED WHEN TOLD TO PRESS");
        }
        if (dialogueManagerScript.clicked || (keyPress2 && rachetMechanismIndex == 2))
        {
            // ActuatorBarScript.Instance.storyModeLock = true;
            if (rachetMechanismIndex == 1)
            {
                AddToQueue("P03_MECHANISM_Ratchet1");
                print("1");
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 2)
            {
                AddToQueue("P03_MECHANISM_Ratchet2");
                ActuatorBarScript.Instance.storyModeLock = true;
                if (!keyPress2) 
                {
                    KeyInputManagerScript.Instance.KeyPress("A");
                }
                else
                {
                    dialogueManagerScript.cutInDialogue = true;
                }
                print("2");
            }
            else if (rachetMechanismIndex == 3)
            {
                AddToQueue("P03_MECHANISM_Ratchet3");
                print("3");
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 4)
            {
                AddToQueue("P03_MECHANISM_Ratchet4");
                ActuatorBarScript.Instance.storyModeLock = false;
                KeyInputManagerScript.Instance.KeyRelease("A");
                dialogueManagerScript.cutInDialogue = true;
                print("4");
            }
            else if (rachetMechanismIndex == 5)
            {
                AddToQueue("P03_MECHANISM_Ratchet5");
                AddToQueue("P03_MECHANISM_Reflector1");
                nextFunction = P03_MECHANISM_Reflector;
                dialogueManagerScript.newDialogue = true;
                return;
            }
            rachetMechanismIndex++;
            dialogueManagerScript.clicked = false;

        }
    }

    private int reflectorMechanismIndex = 1;

    private void P03_MECHANISM_Reflector()
    {
        if (dialogueManagerScript.clicked)
        {
            if (reflectorMechanismIndex == 1)
            {
                print("MOVING TO ROTOR CAMERA");
                virtualCamera.ActivateCameraReflector();
            }

            else if (reflectorMechanismIndex == 2)
            {
                AddToQueue("P03_MECHANISM_Reflector2");
            }
            else if (reflectorMechanismIndex == 3)
            {
                AddToQueue("P03_MECHANISM_Reflector3");
            }
            else if (reflectorMechanismIndex == 4)
            {
                AddToQueue("P03_MECHANISM_Reflector4");
                AddToQueue("P03_MECHANISM_Closing1");
                nextFunction = P03_MECHANISM_Closing;
                dialogueManagerScript.newDialogue = true;
                dialogueManagerScript.clicked = false;
                return;
            }
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            reflectorMechanismIndex++;
        }
    }

    private int mechanismClosingIndex = 1;
    private void P03_MECHANISM_Closing()
    {
        virtualCamera.ActivateCameraBlackCoverFlap();
        woodenBoxBack.SetActive(true);
        blackBoxBack.SetActive(true);
        if (dialogueManagerScript.clicked && mechanismClosingIndex == 1)
        {
            AddToQueue("P03_MECHANISM_Closing2");
            mechanismClosingIndex++;
            enigmaMachine.EnableBlackCover(true, false, false, false);
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            AddToQueue("P03_MECHANISM_Closing3");
            nextFunction = P04_DEMO_SetUp;
            dialogueManagerScript.newDialogue = true;
        }
    }


/// <summary>
/// 
///  P04 DEMO
/// 
/// </summary>

    private void P04_DEMO_SetUp()
    {
        if (dialogueManagerScript.clicked)
        {
            AddToQueue("P04_DEMO_Opening");
            nextFunction = P04_DEMO_TypingWETTERSetUp;
            virtualCamera.ActivateCameraOverall();
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
        }
    }

    // Today's Setting:
    public string rotorL = "III";
    public string rotorM = "I";
    public string rotorR = "V";

    public int rotorLPosition = 17;
    public int rotorMPosition = 8;
    public int rotorRPosition = 5;

    private void P04_DEMO_TypingWETTERSetUp()
    {
        enigmaMachine.EnableWoodenBox(true, false);
        enigmaMachine.EnableBlackCover(true, true, true, false);
        enigmaMachine.EnableKey(true, true, true, true);
        enigmaMachine.EnableRotors(true, true, true, true, true, true);
        rotorLPositionMOVING = rotorLPosition;
        rotorMPositionMOVING = rotorMPosition;
        rotorRPositionMOVING = rotorRPosition;

        currentFunction = P04_DEMO_TypingWETTERMistakes;
        P04_DEMO_TypingWETTERMistakes();
    }


    private bool zoomIntoPowerKnob = false;
    private bool printedBatteryOff3 = false;
    private bool correctingRotor = false;

    private void P04_DEMO_TypingWETTERMistakes()
    {
        // Power state
        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraBlackCoverFlap.Priority) enigmaMachine.EnableBlackCover(false, true, !GameManagerScript.Instance.powerOn, false);
        else enigmaMachine.EnableBlackCover(true, true, !GameManagerScript.Instance.powerOn, false);
        // if (GameManagerScript.Instance.powerOn)
        // {
        //     enigmaMachine.EnableBlackCover(true, true, false, false);
        // }
        if (!GameManagerScript.Instance.powerOn && !KeyInputManagerScript.Instance.noKeyPressed)
        {
            AddToQueue("P04_DEMO_BatteryOff1");
            AddToQueue("P04_DEMO_BatteryOff2");
            dialogueManagerScript.cutInDialogue = true;
            zoomIntoPowerKnob = true;
            dialogueManagerScript.clicked = false;
        }

        if (zoomIntoPowerKnob)
        {
            enigmaMachine.EnableBlackCover(false, false, true, false);
            if (dialogueManagerScript.clicked && !GameManagerScript.Instance.powerOn)
            {
                virtualCamera.ActivateCameraPowerKnob();
                dialogueManagerScript.clicked = false;
            }
            else if (GameManagerScript.Instance.powerOn && !printedBatteryOff3)
            {
                AddToQueue("P04_DEMO_BatteryOff3");
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
                printedBatteryOff3 = true;
            }
            else if (dialogueManagerScript.clicked && GameManagerScript.Instance.powerOn)
            {
                virtualCamera.ActivateCameraOverall();
                zoomIntoPowerKnob = false;
                dialogueManagerScript.clicked = false;
            }
        }

        if (!GameManagerScript.Instance.powerOn || KeyInputManagerScript.Instance.noKeyPressed) return;

        if (!CorrectRotorPosition(rotorL, rotorM, rotorR, rotorLPosition, rotorMPosition, rotorRPosition) && !correctingRotor)
        {
            AddToQueue("P04_DEMO_EverythingWrong1");
            nextFunction = P04_DEMO_CorrectingRotorDialogue;
            correctingRotor = true;
            print("Rotor not correct");
        }
        else
        {
            nextFunction = P04_DEMO_EncryptingWETTER;
            AddToQueue("P04_DEMO_CorrectRotorFirstTry");
            rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
            rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
            rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
            WETTERarray.Dequeue();
            print("Rotor correct");
        }
        dialogueManagerScript.newDialogue = true;
        // dialogueManagerScript.clicked = false;
    }

    private bool CorrectRotorPosition(string rotorL, string rotorM, string rotorR, int rotorLPosition, int rotorMPosition, int rotorRPosition)
    {
        RotorMasterScript rotor1 = GameManagerScript.Instance.ReturnRotor(1);
        RotorMasterScript rotor2 = GameManagerScript.Instance.ReturnRotor(2);
        RotorMasterScript rotor3 = GameManagerScript.Instance.ReturnRotor(3);
        print($"{rotor3.rotorName} {rotorL} {rotor2.rotorName} {rotorM} {rotor1.rotorName} {rotorR}");
        if (rotor3.rotorName != rotorL || rotor2.rotorName != rotorM || rotor1.rotorName != rotorR)
        {
            return false;
        }
        int rotor1Position = rotor1.GetComponent<RotorScript>().rotorValue;
        int rotor2Position = rotor2.GetComponent<RotorScript>().rotorValue;
        int rotor3Position = rotor3.GetComponent<RotorScript>().rotorValue;
        print($"{rotor3Position} {rotorLPosition} {rotor2Position} {rotorMPosition} {rotor1Position} {rotorRPosition}");
        rotorLWrong = rotor3Position != rotorLPosition;
        rotorMWrong = rotor2Position != rotorMPosition;
        rotorRWrong = rotor1Position != rotorRPosition;
        if (rotor3Position != rotorLPosition || rotor2Position != rotorMPosition || rotor1Position != rotorRPosition)
        {
            CheckRotor(rotor3Position, rotorLPosition, rotor3.GetComponent<RotorScript>());
            CheckRotor(rotor2Position, rotorMPosition, rotor2.GetComponent<RotorScript>());
            CheckRotor(rotor1Position, rotorRPosition, rotor1.GetComponent<RotorScript>());
            return false;
        }
        return true;
    }

    private void CheckRotor(int currentRotorPosition, int properRotorPosition, RotorScript rotor)
    {
        if (currentRotorPosition-1 == properRotorPosition)
        {
            rotor.deSpinRotor = true;
        }
        else if (currentRotorPosition == properRotorPosition)
        {
            rotor.stopRotor = true;
        }
        else if (currentRotorPosition+1 == properRotorPosition)
        {
            rotor.spinRotor = true;
        }
    }


    private int correctingRotorIndex = 2;
    public void P04_DEMO_CorrectingRotorDialogue()
    {
        if (!dialogueManagerScript.clicked) return;
        dialogueManagerScript.clicked = false;
        if (correctingRotorIndex == 1)
        {
            // AddToQueue("P04_DEMO_EverythingWrong1");
        }
        else if (correctingRotorIndex == 2)
        {
            AddToQueue("P04_DEMO_EverythingWrong2");
        }
        else if (correctingRotorIndex == 3)
        {
            AddToQueue("P04_DEMO_EverythingWrong3");
            enigmaMachine.EnableKeySheet(true);
        }
        else if (correctingRotorIndex == 4)
        {
            enigmaMachine.EnableKeySheet(true); 
            AddToQueue("P04_DEMO_EverythingWrong4");
        }
        else if (correctingRotorIndex == 5)
        {
            if (PlayerPickUpScript.Instance.heldObject) AddToQueue("P04_DEMO_EverythingWrong5");
            else return;
            // Enable bucket probably / Or highlight it
        }
        else if (correctingRotorIndex == 6)
        {
            AddToQueue("P04_DEMO_EverythingWrong6");
            enigmaMachine.EnableKeySheet(true);
        }
        else if (correctingRotorIndex == 7)
        {
            AddToQueue("P04_DEMO_EverythingWrong7");
        }
        else if (correctingRotorIndex == 8)
        {
            AddToQueue("P04_DEMO_EverythingWrong8");
            enigmaMachine.EnableRotors(true, true, true, true, true, true);
        }
        else if (correctingRotorIndex == 9)
        {
            AddToQueue("P04_DEMO_EverythingWrong9");
        }
        else if (correctingRotorIndex == 10)
        {
            AddToQueue("P04_DEMO_EverythingWrong10");
        }
        else if (correctingRotorIndex == 11)
        {
            AddToQueue("P04_DEMO_EverythingWrong11");
            nextFunction = P04_DEMO_CorrectingRotor;
            dialogueManagerScript.newDialogue = true;
        }
        correctingRotorIndex++;
        dialogueManagerScript.cutInDialogue = true;
    } 

    public void P04_DEMO_CorrectingRotor()
    {
        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraBlackCoverFlap.Priority)
        {
            enigmaMachine.EnableBlackCover(false, true, false, false);  
            enigmaMachine.EnableRotors(rotorMWrong, true, rotorLWrong, true, rotorRWrong, true);
        } 

        else 
        {  
            enigmaMachine.EnableBlackCover(true, true, false, false);
            enigmaMachine.EnableRotors(true, true, true, true, true, true);
        }
        enigmaMachine.EnableKeySheet(true);
        
        if (CorrectRotorPosition(rotorL, rotorM, rotorR, rotorLPosition, rotorMPosition, rotorRPosition))
        {
            AddToQueue("P04_DEMO_CorrectRotorAfterTold");
            nextFunction = P04_DEMO_EncryptingWETTER;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
        }
    }

    private bool P004MultipleLetterDown = false;
    private bool P004WrongLetterDown = false;
    private bool P004LetterClicked = false;

    private int rotorLPositionMOVING;
    private int rotorMPositionMOVING;
    private int rotorRPositionMOVING;

    private bool rotorLWrong = false;
    private bool rotorMWrong = false;
    private bool rotorRWrong = false;


    private Queue<char> WETTERarray = new Queue<char> (new[] {'W', 'E', 'T', 'T', 'E', 'R'});
    // private Queue<char> WETTERarray = new Queue<char>();
    public char P04lastLetter = ' ';

    // If wrong input pressed, then do not allow any key input
    public void P04_DEMO_EncryptingWETTER()
    {
        enigmaMachine.EnableBlackCover(false, true, false, false);
        enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
        if (P004WrongLetterDown) enigmaMachine.EnableKey(false, false, false, true);
        else enigmaMachine.EnableKey(true, true, true, true);

        // More than 1 letter pressed at once
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 1 && !MultipleLetterDown)
        {
            AddToQueue("P02_TYPING_TypingFast");
            MultipleLetterDown = true;
            dialogueManagerScript.cutInDialogue = true;
        }
        // Wrong letter pressed
        // Need to rewind rotor
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') != WETTERarray.Peek() && !LetterClicked)
        {
            P004WrongLetterDown = true;
            if (!WrongLetterDown) {
                AddToQueue("P02_TYPING_WrongLetter");
            }
            AddToQueue("P04_DEMO_IncorrectKeyPress");
            if (GameManagerScript.Instance.spinRotor2 && GameManagerScript.Instance.spinRotor3)
            {
                AddToQueue("P04_DEMO_IncorrectKeyPressOneTwoThreeRotor");
            }
            else if (GameManagerScript.Instance.spinRotor2)
            {
                AddToQueue("P04_DEMO_IncorrectKeyPressOneTwoRotor");
            }
            else
            {
                AddToQueue("P04_DEMO_IncorrectKeyPressOneRotor");
            }
            WrongLetterDown = true;
            dialogueManagerScript.cutInDialogue = true;
        }

        // Correct Key Pressed
        else if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')  == WETTERarray.Peek() && !LetterClicked)
        {
            rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
            rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
            rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
            WETTERarray.Dequeue();
        }
        // Check that the rotor is back to the correct position
        else if (P004WrongLetterDown && CorrectRotorPosition(rotorL, rotorM, rotorR, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING))
        {
            AddToQueue("P04_DEMO_IncorrectKeyPress2");
            dialogueManagerScript.cutInDialogue = true;
            P004WrongLetterDown = false;
        }

        if (WETTERarray.Count == 0)
        {
            print("Completed WETTER");
            AddToQueue("P04_DEMO_Complete");
            AddToQueue("P05_PLUG_Opening1");
            nextFunction = P05_PLUGBOARD_Intro;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            return;
        }

        LetterClicked = KeyInputManagerScript.Instance.keyHeldDownList.Count > 0;
    }

    private void P05_PLUGBOARD_Intro()
    {
        // print("IN PLUGBOARD INTRO");
        enigmaMachine.EnableWoodenBox(true, true);
        if (dialogueManagerScript.clicked)
        {
            AddToQueue("P05_PLUG_Opening2");
            nextFunction = P05_PLUGBOARD_ExplanationBefore;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
        }
    }

    private int P05ExplanationBeforeInt = 1;
    private void P05_PLUGBOARD_ExplanationBefore()
    {
        enigmaMachine.EnableBlackCover(false, true, true, false);
        // enigmaMachine.EnableRotors(true, true, true, false, false, false);
        enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
        if (P05ExplanationBeforeInt >= 4 && CorrectRotorPosition(rotorL, rotorM, rotorR, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING))
        // if (P05ExplanationBeforeInt >= 4 && CorrectRotorPosition("III", "II", "I", 1, 1, 1))
        {
            AddToQueue("P05_PLUG_ExplanationBefore5");
            nextFunction = P05_PLUG_ExplanationMiddle;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
        }
        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraBlackCoverFlap.Priority)
        {
            enigmaMachine.EnableBlackCover(false, true, false, false);  
            // enigmaMachine.EnableRotors(rotorMWrong, true, rotorLWrong, true, rotorRWrong, true);
            // enigmaMachine.EnableRotors(true, true, true, false, false, false);
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
        } 

        if (!dialogueManagerScript.clicked || P05ExplanationBeforeInt > 4) return;
        if (P05ExplanationBeforeInt == 1)
        {
            enigmaMachine.EnableSingleKey('A', true, true);
            AddToQueue("P05_PLUG_ExplanationBefore1");
        }
        else if (P05ExplanationBeforeInt == 2)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 1) return;
            enigmaMachine.EnableSingleKey('B', true, true);
            AddToQueue("P05_PLUG_ExplanationBefore2");
        }
        else if (P05ExplanationBeforeInt == 3)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 2) return;
            AddToQueue("P05_PLUG_ExplanationBefore3");
        }
        else if (P05ExplanationBeforeInt == 4)
        {
            AddToQueue("P05_PLUG_ExplanationBefore4");
            enigmaMachine.EnableSingleKey('A', false, false);
            enigmaMachine.EnableSingleKey('B', false, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            CorrectRotorPosition(rotorL, rotorM, rotorR, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING);
            // CorrectRotorPosition("III", "II", "I", 1, 1, 1);
        }
        P05ExplanationBeforeInt++;
        dialogueManagerScript.clicked = false;
        dialogueManagerScript.cutInDialogue = true;
    }

    private int P05ExplanationMiddleInt = 1;
    private void P05_PLUG_ExplanationMiddle()
    {
        enigmaMachine.EnableWoodenBox(false, true);
        if (!dialogueManagerScript.clicked) return;
        if (P05ExplanationMiddleInt == 1)
        {
            // if (!AnimationHandlerScript.Instance.ReturnPlugBoardState()) return;
            virtualCamera.ActivateCameraOverall();
            AddToQueue("P05_PLUG_ExplanationMiddle1");
        }
        else if (P05ExplanationMiddleInt == 2)
        {
            if (!AnimationHandlerScript.Instance.ReturnPlugBoardState()) return;
            virtualCamera.ActivateCameraPlugBoard();
            AddToQueue("P05_PLUG_ExplanationMiddle2");
        }
        else if (P05ExplanationMiddleInt == 3)
        {
            if (!PlugboardSetProperly('A', 'B')) return;
            print("SET PLUGBOARD CORRECTLY");
            AddToQueue("P05_PLUG_ExplanationMiddle3");
        }
        else if (P05ExplanationMiddleInt == 4)
        {
            AddToQueue("P05_PLUG_ExplanationMiddle4");
            virtualCamera.ActivateCameraKeyBoard();
            nextFunction = P05_PLUG_ExplanationAfter;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
        }
    
    
        P05ExplanationMiddleInt++;
        dialogueManagerScript.clicked = false;
        dialogueManagerScript.cutInDialogue = true;
    }
    
    private bool PlugboardSetProperly(char character1, char character2)
    {
        int charInt1 = character1 - 'A';
        int charInt2 = character2 - 'A';

        if (GameManagerScript.Instance.PlugBoard[charInt1] == charInt2 && GameManagerScript.Instance.PlugBoard[charInt2] == charInt1)
        {
            return true;
        }
        return false;
    }

    private int P05ExplanationAfterInt = 0;
    private void P05_PLUG_ExplanationAfter()
    {
        enigmaMachine.EnableWoodenBox(true, true);
        // TEMP adding in extra enables 
        // enigmaMachine.EnableSingleKey('A', true, true);
        enigmaMachine.EnableBlackCover(true, false, true, false);

        print($"IN AFTER STORY {P05ExplanationAfterInt}");
        if (P05ExplanationAfterInt == 0)
        {
            enigmaMachine.EnableSingleKey('A', true, true);
            P05ExplanationAfterInt++;
        }
        if (!dialogueManagerScript.clicked) return;
        if (P05ExplanationAfterInt == 1)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 1) return;
            AddToQueue("P05_PLUG_ExplanationAfter1");
            enigmaMachine.EnableSingleKey('B', true, true);
        }
        else if (P05ExplanationAfterInt == 2)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 2) return;
            AddToQueue("P05_PLUG_ExplanationAfter2");
        }
        else if (P05ExplanationAfterInt == 3)
        {
            AddToQueue("P05_PLUG_ExplanationAfter3");
        }
        else if (P05ExplanationAfterInt == 4)
        {
            AddToQueue("P05_PLUG_ExplanationAfter4");
            AddToQueue("P06_ELECTRICITY_Opening1");
            enigmaMachine.EnableSingleKey('A', false, false);
            enigmaMachine.EnableSingleKey('B', false, false);
            nextFunction = P06_ELECTRIC_Opening;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            return;
        }

        P05ExplanationAfterInt++;
        dialogueManagerScript.clicked = false;
        dialogueManagerScript.cutInDialogue = true;
    }
    

////
/// Phase 6 Electricity Animation
/// 

    private int electricInt = 1;
    private char electricChar = 'A';
    private void P06_ELECTRIC_Opening()
    {
        // TEMP
        // enigmaMachine.EnableWoodenBox(true, true);
        // enigmaMachine.EnableBlackCover(true, false, true, true);
        // print("IN ELECTRIC SCRIPT");
        if (!dialogueManagerScript.clicked) return;
        if (electricInt == 1)
        {
            AddToQueue("P06_ELECTRICITY_Opening2");
            AddToQueue("P06_ELECTRICITY_Opening3");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore1");
            KeyInputManagerScript.Instance.pauseWire = true;
        }
        else if (electricInt == 2)
        {
            enigmaMachine.EnableBlackCover(true, false, false, false);
            if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
            {
                AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore2");
            }
        }

        else if (electricInt == 3)
        {
            virtualCamera.ActivateCameraKeySwitchABack();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore3");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore4");
        }

        else if (electricInt == 4)
        {
            virtualCamera.ActivateCameraKeySwitchAFront();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore5");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore6");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore7");
        }
        else if (electricInt == 5)
        {
            enigmaMachine.EnableSingleKey('A', true, true);
            if (!KeyInputManagerScript.Instance.noKeyPressed)
            {
                AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore8");
            }
            else
            {
                return;
            }
        }
        else if (electricInt == 6)
        {
            virtualCamera.ActivateCameraPowerCableIn();
            AddToQueue("P06_ELECTRICITY_ExplanationBattery1");
        }
        else if (electricInt == 7) {
            virtualCamera.ActivateCameraPowerToSwitchRight();
            AddToQueue("P06_ELECTRICITY_ExplanationBattery2");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 4);
        }
        else if (electricInt == 8)
        {
            virtualCamera.ActivateCameraKeySwitchABack();
            AddToQueue("P06_ELECTRICITY_ExplanationBattery3");
            AddToQueue("P06_ELECTRICITY_ExplanationBattery4");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 0);
        }
        else if (electricInt == 9) {
            virtualCamera.ActivateCameraPowerToSwitchLeft();
            AddToQueue("P06_ELECTRICITY_ExplanationBattery5");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 10)
        {
            virtualCamera.ActivateCameraPowerToSwitchRight();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore1");
        }
        else if (electricInt == 11)
        {
            virtualCamera.ActivateCameraSwitchToPlug();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore2");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 12)
        {
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 13)
        {
            virtualCamera.ActivateCameraPlugBoardA();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore3");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 14)
        {
            virtualCamera.ActivateCameraPlugBoard();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore4");
        }
        else if (electricInt == 15) {
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore5");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 16)
        {
            virtualCamera.ActivateCameraSwitchToPlug();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore6");
            // AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore5");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 17)
        {
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 18)
        {
            virtualCamera.ActivateCameraRotorZoomIn();
            AddToQueue("P06_ELECTRICITY_ExplanationRotor1");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor2");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor3");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor4");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor5");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 8);
        }
        else if (electricInt == 19)
        {
            virtualCamera.ActivateCameraSwitchToPlug();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardAfter1");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 20)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardAfter2");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 21)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardAfter3");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 22)
        {
            virtualCamera.ActivateCameraPowerToSwitchRight();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter1");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 23)
        {
            virtualCamera.ActivateCameraKeySwitchABack();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter2");
        }
        else if (electricInt == 24)
        {
            virtualCamera.ActivateCameraPowerToSwitchLeft();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter3");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 2);
        }
        else if (electricInt == 25)
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
            AddToQueue("P06_ELECTRICITY_ExplanationBulb1");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb2");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb3");
        }
        else if (electricInt == 26)
        {
            virtualCamera.ActivateCameraPowerCableIn();
            AddToQueue("P06_ELECTRICITY_ExplanationBulb4");
        }
        else if (electricInt == 27)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationBulb5");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb6");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 10);
        }
        else if (electricInt == 28)
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
            AddToQueue("P06_ELECTRICITY_Closing1");
            nextFunction = P06_ELECTRICITY_Closing;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            KeyInputManagerScript.Instance.pauseWire = false;
            enigmaMachine.EnableSingleKey('A', false, false);
            return;
        }


        electricInt++;
        dialogueManagerScript.clicked = false;
        dialogueManagerScript.cutInDialogue = true;
    }

    private int P06ClosingIndex = 2;
    private void P06_ELECTRICITY_Closing()
    {

        //TEMP
        // enigmaMachine.EnableWoodenBox(true, true);
        enigmaMachine.EnableBlackCover(true, false, false, false);
        if (!dialogueManagerScript.clicked) return;
        if (P06ClosingIndex == 2)
        {
            AddToQueue("P06_ELECTRICITY_Closing2");
            print("STORY morse code not starting 2");
            virtualCamera.ActivateCameraOverall();
            P06ClosingIndex++;
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P06ClosingIndex == 3 && !AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            AddToQueue("P06_ELECTRICITY_Closing3");
            AddToQueue("P06_ELECTRICITY_Closing4");
            AddToQueue("P07_MORSE_Opening1");
            AddToQueue("P07_MORSE_Opening2");
            print("STORY morse code starting");
            // TEMP to skip morse code
            // morseCode.finished = false;
            nextFunction = P07_MORSE_Opening;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            return;
        }
        dialogueManagerScript.clicked = false;
    }


    public GameObject morseCodeCanvas; 
    public MorseCodeScript morseCode = MorseCodeScript.Instance;
    private int wrongMorseIndex = 1;
    private string wrongMorseText = "P07_MORSE_WrongInput";
    private void P07_MORSE_Opening()
    {
        print($"IN MORSE CODE {morseCode.finished}");
        if (dialogueManagerScript.clicked) morseCodeCanvas.SetActive(true);
        // TEMP
        if (morseCode.finished)
        {
            morseCodeCanvas.SetActive(false);
            print("STORY morse code Ending");
            morseCodeCanvas.SetActive(false);
            AddToQueue("P07_MORSE_Closing");
            encryptionText.SetActive(true);
            plainTextBox.text = "UOM ";
            cipherTextBox.text = P08cipherText;
            nextFunction = P08_DECRYPT_Opening;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.cutInDialogue = false;
            print("STORY morse code Ending part 2");
            return;
        }
        
        else if (morseCode.mistake)
        {
            AddToQueue(wrongMorseText + wrongMorseIndex);
            wrongMorseIndex++;
            if (wrongMorseIndex > 10)
            {
                wrongMorseIndex = 1;
            }
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            morseCode.mistake = false;
        }
    }



    public GameObject encryptionText;
    public TMP_Text plainTextBox;
    public TMP_Text cipherTextBox;

    public string P08cipherText = "UOM YZV QJPVP GUZHQ IJWCJ SXDBK"; 

    private int P08DecryptOpeningInt = 1;
    private void P08_DECRYPT_Opening()
    {
        // TEMP
        // enigmaMachine.EnableWoodenBox(true, true);
        print("IN DECRYPT MESSAGE");     
        if (!dialogueManagerScript.clicked) return;   
        if (P08DecryptOpeningInt == 1)
        {
            // TEMP
            // encryptionText.SetActive(true);
            // plainTextBox.text = "UOM ";
            // cipherTextBox.text = P08cipherText;

            AddToQueue("P08_DECRYPT_Opening1");
            AddToQueue("P08_DECRYPT_Opening2");
            AddToQueue("P08_DECRYPT_Opening3");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            enigmaMachine.EnableBlackCover(false, true, true, false);
        }
        else if (P08DecryptOpeningInt == 2)
        {
            // TEMP

//            enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 

            // if (!CorrectRotorPosition("III", "II", "I", 21, 15, 13)) return;
            if (!CorrectRotorPosition("III", "I", "V", 21, 15, 13)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false); 
            P08DecryptOpeningInt++;
        }

        else if (P08DecryptOpeningInt == 3)
        {
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            enigmaMachine.EnableBlackCover(false, true, true, false);
            enigmaMachine.EnableWoodenBox(false, true);
            AddToQueue("P08_DECRYPT_SetPlugBoard1");
            AddToQueue("P08_DECRYPT_SetPlugBoard2");
            P08DecryptOpeningInt++;
        }

        else if (P08DecryptOpeningInt == 4)
        {
            if (PlugboardSetProperly('G', 'O') && PlugboardSetProperly('T', 'W'))
            {
                AddToQueue("P08_DECRYPT_DecipherRotorSettings1");
                AddToQueue("P08_DECRYPT_DecipherRotorSettings2");
                AddToQueue("P08_DECRYPT_DecipherRotorSettings3");
                P08DecryptOpeningInt++;
                dialogueManagerScript.clicked = false;
                dialogueManagerScript.cutInDialogue = true;
            }
        }
        
        else if (P08DecryptOpeningInt == 5)
        {
            enigmaMachine.EnableSingleKey('Y', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                plainTextBox.text += "M";
            }
        }
        else if (P08DecryptOpeningInt == 6)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('Y', false, false);
                P08DecryptOpeningInt++;
            }
        }
        else if (P08DecryptOpeningInt == 7)
        {
            enigmaMachine.EnableSingleKey('Z', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                plainTextBox.text += "A";
            }
        }
        else if (P08DecryptOpeningInt == 8)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('Z', false, false);
                P08DecryptOpeningInt++;
            }
        }
        else if (P08DecryptOpeningInt == 9)
        {
            enigmaMachine.EnableSingleKey('V', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                plainTextBox.text += "N";
            }
        }
        else if (P08DecryptOpeningInt == 10)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('V', false, false);
                P08DecryptOpeningInt++;
            }
        }
        else if (P08DecryptOpeningInt == 11)
        {
            AddToQueue("P08_DECRYPT_DecipherRotorSettings4");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            enigmaMachine.EnableBlackCover(false, true, true, false);
        }

        else if (P08DecryptOpeningInt == 12)
        {
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 

            // if (!CorrectRotorPosition("III", "II", "I", 13, 1, 14)) return;
            if (!CorrectRotorPosition("III", "I", "V", 13, 1, 14)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            enigmaMachine.EnableBlackCover(false, true, true, false);
            rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
            rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
            rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
            P08DecryptOpeningInt++;
        }
        else if (P08DecryptOpeningInt == 13)
        {
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting1");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting2");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting3");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting4");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting5");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting6");
            AddToQueue("P08_DECRYPT_DecryptText1");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.cutInDialogue = false;
            P08currentCipherLetter = P08ShortenedCipherText[P08cipherTextIndex];
            nextFunction = P08_DECRYPT_DecryptText;
            return;
        }
    }

    public string P08ShortenedCipherText = "QJPVPGUZHQIJWCJSXDBK";  
    private int P08cipherTextIndex = 0;
    private bool P08keyHeldDown = false;
    private bool P08correct = false;
    private bool P08wrongKeyPress = false;
    private char P08currentCipherLetter = 'Q';
    private char P08comparisonChar = ' ';
    private bool  P08finished = false;

    private string P08wrongLetterSentence = "P08_DECRYPT_WrongTypingMistake";
    private int P08wrongLetterSentenceCounter = 1;


    private void P08_DECRYPT_DecryptText()
    {
        enigmaMachine.EnableBlackCover(false, true, false, false);
        // Temp
        // enigmaMachine.EnableWoodenBox(true, true);
        if (P08wrongKeyPress) enigmaMachine.EnableKey(false, false, false, true);
        else                  enigmaMachine.EnableKey(true, true, true, true);
        dialogueManagerScript.clicked = false;

        if (P08wrongKeyPress)
        {
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 

            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition("III", "I", "V", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            P08wrongKeyPress = false;
            return;
        }

        if (P08finished)
        {
            AddToQueue("P08_DECRYPT_Closing1");
            nextFunction = P08_DECRYPT_Closing;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            return;
        } 

        
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 0 && P08keyHeldDown) 
        {
            if (P08correct)
            {
                AddToPlainText(P08currentCipherLetter);
                P08cipherTextIndex++;
                if (P08cipherTextIndex >= P08ShortenedCipherText.Length)
                {
                    P08finished = true;
                }
                rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
                rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
                rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
                P08currentCipherLetter = P08ShortenedCipherText[P08cipherTextIndex];
                P08correct = false;
            }
            else
            {
                P08wrongKeyPress = true;
                AddToQueue(P08wrongLetterSentence + P08wrongLetterSentenceCounter);
                P08wrongLetterSentenceCounter++;
                if (P08wrongLetterSentenceCounter >= 10)
                {
                    P08wrongLetterSentenceCounter = 0;
                }
                dialogueManagerScript.cutInDialogue = true;
            }
            P08keyHeldDown = false;
            return;
        }

        if (P08correct) return;

        foreach (Char keyPress in KeyInputManagerScript.Instance.keyHeldDownList)
        {
            P08comparisonChar = (char)(keyPress + 'A');
            P08keyHeldDown = true;
            // print($"DECRYPTING P08comparisonChar = {char.ToUpperInvariant(keyPress)}   P08currentCipherLetter = {char.ToUpperInvariant(P08currentCipherLetter)} ");
            // if (char.ToUpperInvariant(keyPress) == char.ToUpperInvariant(P08currentCipherLetter))
            print($"Decrypting QWERTY {P08comparisonChar}     QWERTY {P08currentCipherLetter}");
            if (P08comparisonChar == P08currentCipherLetter)
            {
                P08correct = true;
            }
        }

    }

    private void AddToPlainText(Char newCipherChar)
    {
        if ((plainTextBox.text.Length - 7) % 6 == 0)
        {
            plainTextBox.text += " ";
        }
        plainTextBox.text += (char)(GameManagerScript.Instance.FindEncryptedText(newCipherChar.ToString()) + 'A');
    }

    private void AddToCipherText(Char newPlainChar)
    {
        if ((cipherTextBox.text.Length - 7) % 6 == 0)
        {
            cipherTextBox.text += " ";
        }
        cipherTextBox.text += (char)(GameManagerScript.Instance.FindEncryptedText(newPlainChar.ToString()) + 'A');
    }

    private bool P08_DECRYPT_closingFlag = false; 
    private void P08_DECRYPT_Closing()
    {
        print("IN P08_DECRYPT_Closing");
        if (!P08_DECRYPT_closingFlag)
        {
            AddToQueue("P08_DECRYPT_Closing2");
            AddToQueue("P08_DECRYPT_Closing3");
            P08_DECRYPT_closingFlag = true;
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
        }
        if (dialogueManagerScript.clicked)
        {
            AddToQueue("P08_DECRYPT_Closing4");
            nextFunction = P09_BROKEN_SettingRotor;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
        }
    }


    private int P09_BROKEN_SettingRotorInt = 1;
    private bool P09keyAlreadyPressed = false;
    private void P09_BROKEN_SettingRotor()
    {

        // TEMP for allowing box to open and close

        if (P09_BROKEN_SettingRotorInt == 1)
        {
            AddToQueue("P09_BROKEN_RotorSetting1");
            rotorLPositionMOVING = 20;
            rotorMPositionMOVING = 15;
            rotorRPositionMOVING = 15;
            dialogueManagerScript.cutInDialogue = true;
            // TEMP true for battery
            // enigmaMachine.EnableBlackCover(false, true, true, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            enigmaMachine.EnableWoodenBox(true, false);
        }
        else if (P09_BROKEN_SettingRotorInt == 2)
        {
            // TEMP for making 123 rotors interactable
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 

            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition("III", "I", "V", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            AddToQueue("P09_BROKEN_RotorSetting2");
            enigmaMachine.EnableSingleKey('T', true, false);
            dialogueManagerScript.cutInDialogue = true;
        }
        // IF for pressing T
        else if (P09_BROKEN_SettingRotorInt == 3)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) return;
            P09keyAlreadyPressed = true;
        }
        // If for pressing I
        else if (P09_BROKEN_SettingRotorInt == 4)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) 
            {
                enigmaMachine.EnableSingleKey('T', false, false);
                enigmaMachine.EnableSingleKey('I', true, false);
                P09keyAlreadyPressed = false;
                print("IN NO PRESS I");
                return;
            }
            if (P09keyAlreadyPressed) return;
            P09keyAlreadyPressed = true;
            print("IN After PRESS I");
        }
        // If for pressing L
        else if (P09_BROKEN_SettingRotorInt == 5)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) 
            {
                enigmaMachine.EnableSingleKey('I', false, false);
                enigmaMachine.EnableSingleKey('L', true, false);
                P09keyAlreadyPressed = false;
                print("IN NO PRESS L");
                return;
            }
            if (P09keyAlreadyPressed) return;
            print("IN AFTER PRESS L");
            AddToQueue("P09_BROKEN_RotorSetting3");
            dialogueManagerScript.cutInDialogue = true;
            rotorLPositionMOVING = 20;
            rotorMPositionMOVING = 9;
            rotorRPositionMOVING = 12;
        }
        else if (P09_BROKEN_SettingRotorInt == 6)
        {
            // TEMP changing rotor enables
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 

            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition("III", "I", "V", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            AddToQueue("P09_BROKEN_RotorSetting4");
            enigmaMachine.EnableSingleKey('T', true, false);
            dialogueManagerScript.cutInDialogue = true;
            enigmaMachine.EnableKey(true, true, true, true);
        }
        else if (P09_BROKEN_SettingRotorInt == 7)
        {
            if(KeyInputManagerScript.Instance.noKeyPressed) return;
            enigmaMachine.EnableKey(false, false, false, true);
            AddToQueue("P09_BROKEN_Misspelling1");
            AddToQueue("P09_BROKEN_Misspelling2");
            AddToQueue("P09_BROKEN_Misspelling3");
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P09_BROKEN_SettingRotorInt == 8)
        {
            // Change cipher and plain text box here

            // TEMP change rotor enables
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 

            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition("III", "I", "V", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            AddToQueue("P09_BROKEN_Misspelling4");
            nextFunction = P09_BROKEN_FixLightBulb;
            dialogueManagerScript.newDialogue = true;
        }
        else
        {
            return;
        }
        dialogueManagerScript.clicked = false;
        P09_BROKEN_SettingRotorInt++;
    }


    public int P09_BROKEN_FixLightBulbInt = 0;
    private bool P09properMethod = false;
    
    private void P09_BROKEN_FixLightBulb()
    {
        if (P09_BROKEN_FixLightBulbInt == 1)
        {
            print("FNERIOSWNFIEROSW");
            // TEMP battery make true and make wooden box moveable
            // enigmaMachine.EnableWoodenBox(true, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            enigmaMachine.EnableKey(true, true, true, true);
            KeyInputManagerScript.Instance.breakNextBulb = true;
        }
        else if (P09_BROKEN_FixLightBulbInt == 2)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) return;
            AddToQueue("P09_BROKEN_BrokenBulb1");
            AddToQueue("P09_BROKEN_BrokenBulb2");
            AddToQueue("P09_BROKEN_BrokenBulb3");
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P09_BROKEN_FixLightBulbInt == 3)
        {
            enigmaMachine.EnableBlackCover(true, false, false, false);
            enigmaMachine.EnableKey(false, false, false, true);
            if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
            AddToQueue("P09_BROKEN_BrokenBulb4");
            AddToQueue("P09_BROKEN_BrokenBulb5");
            AddToQueue("P09_BROKEN_BrokenBulb6");
            enigmaMachine.EnableBlackCover(true, false, false, false);
            enigmaMachine.EnableKey(true, true, true, true);
            enigmaMachine.EnableBulb(true, true, true, true);
            enigmaMachine.EnableSpareBulb(true);
            enigmaMachine.EnableBin(true);
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P09_BROKEN_FixLightBulbInt == 4)
        {
            P09properMethod = P09properMethod || KeyInputManagerScript.Instance.keyHeldDownList.Count >= 2;
            if (!BulbManager.Instance.bulbFixed) return;
            if (LampTestingScript.Instance.numberOfTries > 4)
            {
                AddToQueue("P09_BROKEN_FixedSlow1");
                AddToQueue("P09_BROKEN_FixedSlow2");
                AddToQueue("P09_BROKEN_FixedSlow3");
                AddToQueue("P09_BROKEN_SymmetryExplain1");
                AddToQueue("P09_BROKEN_SymmetryExplain2");
                AddToQueue("P09_BROKEN_SymmetryExplain3");
            }
            else
            {
                if (P09properMethod)
                {
                    AddToQueue("P09_BROKEN_FixedProperly1");
                    AddToQueue("P09_BROKEN_FixedProperly2");
                }
                else
                {
                    AddToQueue("P09_BROKEN_FixedRandomly1");
                    AddToQueue("P09_BROKEN_FixedRandomly2");
                    AddToQueue("P09_BROKEN_SymmetryExplain1");
                    AddToQueue("P09_BROKEN_SymmetryExplain2");
                    AddToQueue("P09_BROKEN_SymmetryExplain3");
                }
            }
            enigmaMachine.EnableBlackCover(true, true, false, false);
            enigmaMachine.EnableKey(true, true, true, true);
            enigmaMachine.EnableBulb(false, false, false, false);
            enigmaMachine.EnableSpareBulb(false);
            enigmaMachine.EnableBin(false);
            LampTestingScript.Instance.numberOfTries = 0;
            nextFunction = P10_ENCRYPT_EncryptingWordSetUp;
            dialogueManagerScript.newDialogue = true;
        }
        P09_BROKEN_FixLightBulbInt++;
        dialogueManagerScript.clicked = false;
    }


//
// rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
// rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
// rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;


    private bool P10KeyPress = false;
    private bool P10WrongKeyPress = false;
    private string P10wrongKey = "P10_ENCRYPT_WrongKey";
    private int P10wrongKeyInt = 1;
    private string P10fixRotor = "P10_ENCRYPT_FixRotor";
    private int P10fixRotorInt = 1;

    [SerializeField] private string P10plainText = "THIRDXPLATOONXRETREATINGX";
    private int P10currentIndex = 0;

    private int P10bulbBreakingInt = 1;
    private bool P10finishedFixingBulb = false;

    private void P10_ENCRYPT_EncryptingWordSetUp()
    {
        plainTextBox.text = "TOO TIL THIRD XPLAT OONXR ETREA TINGX";
        cipherTextBox.text = "TOO XXX "; 
        encryptionText.SetActive(true);

        // TEMP to interact with keys and power
        enigmaMachine.EnableKey(true, true, true, true);
        // enigmaMachine.EnableBlackCover(false, true, true, false);
        enigmaMachine.EnableBlackCover(false, true, false, false);
        // enigmaMachine.EnableWoodenBox(true, true);
        // rotorLPositionMOVING = 1;
        // rotorMPositionMOVING = 1;
        // rotorRPositionMOVING = 1;

        currentFunction = P10_ENCRYPT_EncryptingWord;
        P10_ENCRYPT_EncryptingWord();
    }

    private void P10_ENCRYPT_EncryptingWord()
    {
        if (KeyInputManagerScript.Instance.noKeyPressed) 
        {
            P10KeyPress = false;
            if (P10WrongKeyPress)
            {
                print("IN WRONG KEY PRESS");
                enigmaMachine.EnableBlackCover(false, true, false, false);
                enigmaMachine.EnableKey(false, false, false, true);
                // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 

                // TEMP rotors set to default position
                enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
                // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                if (!CorrectRotorPosition("III", "I", "V", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                print("EXITED ROTOR FIXING");
                enigmaMachine.EnableRotors(false, false, false, false, false, false);
                enigmaMachine.EnableKey(true, true, true, true);
                P10WrongKeyPress = false;
            }
            
            return;
        }
        
        if (P10KeyPress) return;

        if ((char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') == P10plainText[P10currentIndex])
        {
            if (P10currentIndex == (P10bulbBreakingInt-1) && !P10finishedFixingBulb)
            {
                KeyInputManagerScript.Instance.breakNextBulb = true;
            }
            else if (P10currentIndex == P10bulbBreakingInt && !P10finishedFixingBulb)
            {
                currentFunction = P10_ENCRYPT_BrokenBulb;
                return;
            }
            AddToCipherText(P10plainText[P10currentIndex]);
            P10currentIndex++;
            rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
            rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
            rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
            P10KeyPress = true;
            if (P10currentIndex >= P10plainText.Length)
            {
                AddToQueue("P10_ENCRYPT_TransmissionFinished");
                nextFunction = P11_EVACUATE;
                dialogueManagerScript.newDialogue = true;
                dialogueManagerScript.clicked = false;
            }
        }
        else
        {
            AddToQueue(P10wrongKey + P10wrongKeyInt);
            AddToQueue(P10fixRotor + P10fixRotorInt);
            P10wrongKeyInt++;
            if(P10wrongKeyInt > 6) P10wrongKeyInt = 1;
            P10fixRotorInt++;
            if(P10fixRotorInt > 5) P10fixRotorInt = 1;
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P10WrongKeyPress = true;
        }
        print($"{KeyInputManagerScript.Instance.keyHeldDownList[0]} AND {P10plainText[P10currentIndex]}");

    }

    private bool P10setDialogue = false; 
    private bool P10wrongMethod = false;
    private int P10wrongMethodInt = 1;
    private char P10brokenBulbChar;
    private void P10_ENCRYPT_BrokenBulb()
    {
        // teaching how to do the proper method
        if (P10wrongMethod)
        {
            int placeholder = 0;
            // Move forward when lid closed
            if (P10wrongMethodInt == 1)
            {
                if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
                enigmaMachine.EnableBlackCover(false, true, false, false);
            }
            // Move forward when rotor fixed
            else if (P10wrongMethodInt == 2)
            {
                // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 

                // TEMP rotors set to default position
                enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
                // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                if (!CorrectRotorPosition("III", "I", "V", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                print("EXITED ROTOR FIXING");
                enigmaMachine.EnableRotors(false, false, false, false, false, false);
                enigmaMachine.EnableSingleKey('Q', true, true);
                AddToQueue("P10_ENCRYPT_BrokenBulbExplain3");
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
            }
            // Move forward when Q is pressed
            else if (P10wrongMethodInt == 3)
            {
                if (KeyInputManagerScript.Instance.noKeyPressed) return;
                AddToQueue("P10_ENCRYPT_BrokenBulbExplain4");
                AddToQueue("P10_ENCRYPT_BrokenBulbExplain5");
                enigmaMachine.EnableKey(true, true, true, true);
                enigmaMachine.EnableSingleKey('Q', true, true);
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
            }
            // Move forward when the correct key is found and enable only the single bulb
            else if (P10wrongMethodInt == 4)
            {
                if (!dialogueManagerScript.clicked) return;
                foreach (char keyPressed in KeyInputManagerScript.Instance.keyHeldDownList)
                {
                    print($"QWERTY {(((char)(keyPressed + 'A')).ToString()).ToString()}    {(char)(GameManagerScript.Instance.FindEncryptedText(((char)(keyPressed + 'A')).ToString())+'A')}    {P10plainText[P10currentIndex]}");
                    if((char)(GameManagerScript.Instance.FindEncryptedText(((char)(keyPressed + 'A')).ToString())+'A') == P10plainText[P10currentIndex])
                    {
                        AddToQueue("P10_ENCRYPT_BrokenBulbExplain6");
                        P10wrongMethodInt++;
                        dialogueManagerScript.cutInDialogue = true;
                        dialogueManagerScript.clicked = false;
                        P10brokenBulbChar = (char)(keyPressed + 'A');
                        enigmaMachine.EnableSingleKey('Q', false, false);
                    }
                }
                return;
            }
            // Move forward when no keys pressed and enable everything
            else if (P10wrongMethodInt == 5)
            {
                if (!KeyInputManagerScript.Instance.noKeyPressed) return;
                enigmaMachine.EnableKey(false, false, false, true);
                enigmaMachine.EnableBlackCover(true, false, false, false);
                enigmaMachine.EnableBulb(false, false, false, true);
                enigmaMachine.EnableSingleBulb(P10brokenBulbChar, true);
                enigmaMachine.EnableBin(true);
                enigmaMachine.EnableSpareBulb(true);
            }
            // Move forward when fixed light bulb and only make lid interactble
            else if (P10wrongMethodInt == 6)
            {
                if (!BulbManager.Instance.bulbFixed) return;
                enigmaMachine.DisableAllInteractable();
                enigmaMachine.EnableBlackCover(true, false, false, false);
                AddToQueue("P10_ENCRYPT_FixedBulbSlowly");
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
            }
            // Move forward when lid is closed and then back to encrypting
            else if (P10wrongMethodInt == 7)
            {
                if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
                AddToQueue("Pause");
                
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
                placeholder = 1;
                print($"PRINTING DIALOUGE {placeholder}");
            }
            else if (P10wrongMethodInt == 8 && dialogueManagerScript.clicked)
            {
                AddToQueue("P10_ENCRYPT_FixingRotor");
                dialogueManagerScript.cutInDialogue = true;
                print($"PRINTING UPDATING CURRENT FUNCTION {placeholder}");
                currentFunction = P10_ENCRYPT_EncryptingWord;
                dialogueManagerScript.clicked = false;
                P10WrongKeyPress = true;
                P10finishedFixingBulb = true;
            }
            else
            {
                return;
            }
            print($"ASDF {P10wrongMethodInt} __  {dialogueManagerScript.clicked} __");


            P10wrongMethodInt++;  
            return;          
        }


        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraOverall.Priority) enigmaMachine.EnableBlackCover(false, true, false, false);
        else enigmaMachine.EnableBlackCover(true, true, false, false);

        if (!P10setDialogue)
        {
            AddToQueue("P10_ENCRYPT_BrokenBulbOpening");
            P10setDialogue = true;
            enigmaMachine.EnableBlackCover(true, true, false, false);
            enigmaMachine.EnableBulb(true, true, true, true);
            enigmaMachine.EnableSpareBulb(true);
            enigmaMachine.EnableBin(true);
            // TEMP need to make rotors match what is currently there
            // enigmaMachine.EnableRotors(true, true, true, false, false, false);
            enigmaMachine.EnableRotors(true, false, true, false, true, false);
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
        }
        if (LampTestingScript.Instance.numberOfTries >= 2 && !P10wrongMethod && !PlayerPickUpScript.Instance.heldObject)
        {
            P10wrongMethod = true;
            AddToQueue("P10_ENCRYPT_BrokenBulbExplain1");
            AddToQueue("P10_ENCRYPT_BrokenBulbExplain2");
            enigmaMachine.DisableAllInteractable();
            enigmaMachine.EnableBlackCover(true, false, false, false);
            enigmaMachine.EnableKey(false, false, false, true);
        }

        if (!BulbManager.Instance.bulbFixed) return;

        AddToQueue("P10_ENCRYPT_FixedProperly1");
        AddToQueue("P10_ENCRYPT_FixedProperly2");

        enigmaMachine.DisableAllInteractable();
        enigmaMachine.EnableBlackCover(true, false, false, false);

        LampTestingScript.Instance.numberOfTries = 0;

        P10wrongMethod = true;
        P10wrongMethodInt = 7;
    }


    public Button evacuateButton;
    private bool P11Setup = false;
    private bool evacuatePressed = false;

    private RotorSwappingControllerScript rotorSwappingScript = RotorSwappingControllerScript.Instance;
    public bool rotorShuffled = false;
    private bool pinkSheetdissolved = false;
    private bool plugBoardUnplugged = false;
    private bool badEnd = false;


    private void P11_EVACUATE()
    {
        if (!P11Setup)
        {
            evacuateButton.gameObject.SetActive(true);
            enigmaMachine.EnableWoodenBox(true, true);
            enigmaMachine.EnableBlackCover(true, true, true, false);
            enigmaMachine.EnableRotors(true, true, true, true, true, true);
            enigmaMachine.EnableKeySheet(true);

            rotorSwappingScript.rotorShuffled = false;
            P11Setup = true;
        }

        if (!evacuatePressed) return;
        evacuatePressed = false;
        print("GETTING ROTOR SHUFFLING");
        rotorShuffled = rotorSwappingScript.rotorShuffled;
        print($"AFTER GETTING ROTOR SHUFFLING: {rotorSwappingScript.rotorShuffled} AND {rotorShuffled}");
        plugBoardUnplugged = GameManagerScript.Instance.PlugBoardUnplugged();

        if (!rotorShuffled || !plugBoardUnplugged || GameManagerScript.Instance.powerOn)
        {
            badEnd = true;
            AddToQueue("P11_EVACUATE_Overall1");
            AddToQueue("P11_EVACUATE_Overall2");
            if (!rotorShuffled)
            {
                AddToQueue("P11_EVACUATE_RotorShuffle");
            }
            if (!plugBoardUnplugged)
            {
                AddToQueue("P11_EVACUATE_PlugBoard1");
                AddToQueue("P11_EVACUATE_PlugBoard1");
            }
            if (GameManagerScript.Instance.powerOn)
            {
                AddToQueue("P11_EVACUATE_Power");
            }

            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            return;
        }

        if (badEnd)
        {
            AddToQueue("P11_EVACUATE_BadEnd1");
            AddToQueue("P11_EVACUATE_BadEnd2");
        } 
        else
        {
            AddToQueue("P11_EVACUATE_GoodEnd");
        }
        AddToQueue("P11_EVACUATE_Final");
        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        return;
    }

    public void Evacuate()
    {
        evacuatePressed = true;
    }

}


//////////////////////
/// 
/// /// Phase 2

    // private bool MultipleLetterDown = false;
    // private bool WrongLetterDown = false;
    // private bool LetterClicked = false;

    // private Queue<char> KLAPPEarray = new Queue<char> (new[] {'K', 'L', 'A', 'P', 'P', 'E'});
    // public char lastLetter = ' ';
    // private void P02_TYPING_WriteWord()
    // {
    //     enigmaMachine.EnableKey(true, true, true, false);
    //     if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 1 && !MultipleLetterDown)
    //     {
    //         AddToQueue("P02_TYPING_TypingFast");
    //         MultipleLetterDown = true;
    //         dialogueManagerScript.cutInDialogue = true;
    //     }


    //     if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') != KLAPPEarray.Peek() && !LetterClicked)
    //     {

    //         if (!WrongLetterDown) {
    //             AddToQueue("P02_TYPING_WrongLetter");
    //             WrongLetterDown = true;
    //             dialogueManagerScript.cutInDialogue = true;
    //         }
    //         print($"{(char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') } and {KLAPPEarray.Peek()}");
    //     }
    //     else if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')  == KLAPPEarray.Peek() && !LetterClicked)
    //     {
    //         if (lastLetter == KLAPPEarray.Peek())
    //         {
    //             lastLetter = KLAPPEarray.Dequeue();
    //             AddToQueue("P02_TYPING_CompleteAction1");
    //             AddToQueue("P02_TYPING_CompleteAction2");
    //             AddToQueue("Pause");
    //             dialogueManagerScript.newDialogue = true;
    //             nextFunction = P02_TYPING_LastLetter;
    //             return;
    //         }
    //         lastLetter = KLAPPEarray.Dequeue();
    //     }

    //     LetterClicked = KeyInputManagerScript.Instance.keyHeldDownList.Count > 0;

    // }

    // private void P02_TYPING_LastLetter()
    // {
    //     enigmaMachine.EnableKey(true, true, true, false);
    //     if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1) print($"{(char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') } and {KLAPPEarray.Peek()}");

    //     if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') == KLAPPEarray.Peek())
    //     {
    //         print("MOVING TO LIFT LID");
    //         AddToQueue("P02_TYPING_CompleteAction3");
    //         AddToQueue("P03_MECHANISM_LiftLid1");
    //         AddToQueue("Pause");
    //         dialogueManagerScript.newDialogue = true;
    //         nextFunction = P03_MECHANISM_OpenBlackCover;
            
    //     }
    // }