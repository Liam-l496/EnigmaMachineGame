using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DialogueEventManagerScript : MonoBehaviour
{

    public static DialogueEventManagerScript Instance;

    public SceneDeclutterAnimator declutterAnimator;
    public StoryHelperScript storyHelper;
    private DialogueTextScript dialogueTextScript;
    [Header("Enigma Machine")]
    public EnigmaMachineInteractableControllerScript enigmaMachine;

    // Stores the dialogue that should play next.
    private string nextDialogueKey;

    private DialogueManagerScript dialogueManagerScript;

    public Action nextFunction;

    public Action currentFunction;

    [SerializeField] VirtualCameraScript virtualCamera;

    [Header("Highlight Colour")]
    public Color highlightColour = Color.green;

    [Header("Today Combination")]
    // Added comment
    public const string SET_COMBINATION_THIRD = "III";

    // // Actual Combination
    public const string SET_COMBINATION_SECON = "I";
    public const string SET_COMBINATION_FIRST = "V";


    // // Testing Combination
    // public const string SET_COMBINATION_SECON = "II";
    // public const string SET_COMBINATION_FIRST = "I";



    [Header("WETTER Combination")]
    private const int WETTER_COMBINATION_THIRD = 17;
    private const int WETTER_COMBINATION_SECON = 8;
    private const int WETTER_COMBINATION_FIRST = 21;
    [Header("DECRYPT Combination")]
    private const int DECRYPT_COMBINATION_THIRD = 21;
    private const int DECRYPT_COMBINATION_SECON = 15;
    private const int DECRYPT_COMBINATION_FIRST = 13;
    [Header("DECRYPT Actual Combination")]
    private const int DECRYPT_COMBINATION_THIRD_TRUE = 13;
    private const int DECRYPT_COMBINATION_SECON_TRUE = 1;
    private const int DECRYPT_COMBINATION_FIRST_TRUE = 14;
    [Header("ENCRYPT TOO Combination")]
    private const int ENCRYPT_COMBINATION_THIRD_TOO = 20;
    private const int ENCRYPT_COMBINATION_SECON_TOO = 15;
    private const int ENCRYPT_COMBINATION_FIRST_TOO = 15;
    [Header("ENCRYPT TIL Combination")]
    private const int ENCRYPT_COMBINATION_THIRD_TIL = 20;
    private const int ENCRYPT_COMBINATION_SECON_TIL = 9;
    private const int ENCRYPT_COMBINATION_FIRST_TIL = 12;

    [Header("Dynamic Rotor Movement")]
    private int rotorLPositionMOVING;
    private int rotorMPositionMOVING;
    private int rotorRPositionMOVING;
    private bool rotorLWrong = false;
    private bool rotorMWrong = false;
    private bool rotorRWrong = false;

    [Header("Light Bulb")]
    [SerializeField] private DeskLampScript deskLamp;

    void Awake()
    {
        dialogueTextScript = GetComponent<DialogueTextScript>();
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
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


/////////////////////////////////////////


// HELPER FUNCTIONS

    private bool RotorRewindTaskShown = false;
    private bool WrongInput(string rotorThirdPosition, string rotorSeconPosition, string rotorFirstPosition, int rotorThirdValue, int rotorSeconValue, int rotorFirstValue)
    {
        enigmaMachine.EnableKey(false, false, false, true);
        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
        {
            // enigmaMachine.EnableBlackCover(false, true, false, false);
            EnableRotor(rotorThirdPosition, rotorSeconPosition, rotorFirstPosition);
            SetWindowPulse(false);
        }
        else
        {
            SetWindowPulse(true, true, false);
            DisableRotor();
            enigmaMachine.EnableBlackCover(false, true, false, false);
        }

        if (KeyInputManagerScript.Instance.noKeyPressed)
        {
            if (!RotorRewindTaskShown) 
            {
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_EncryptWETTER", "P04_DEMO_BODY_RotorSettings2");
                RotorRewindTaskShown = true;
            }

            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorThirdValue, rotorSeconValue, rotorFirstValue)) return true;
            DisableRotor();
            SetWindowPulse(true, false, true);
            RotorRewindTaskShown = false;
            enigmaMachine.EnableKey(true, true, true, false);

            return false;
        }
        return true;
    }

    private void SetNewRotorPosition(int rotorThird=-1, int rotorSecon=-1, int rotorFirst=-1)
    {
        dialogueTextScript.HideDialogueBox();
        if (rotorThird == -1) 
        {
            rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
        }
        else
        {
            rotorLPositionMOVING = rotorThird;
        }
        if (rotorSecon == -1) 
        {
            rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
        }
        else
        {
            rotorMPositionMOVING = rotorSecon;
        }
        if (rotorFirst == -1) 
        {
            rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
        }
        else
        {
            rotorRPositionMOVING = rotorFirst;
        }
    }

    private void EnableRotor(string rotorThird, string rotorSecon, string rotorFirst)
    {
        // aaaa
        enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
        // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false);

    }

    private void DisableRotor()
    {
        enigmaMachine.EnableRotors(false, false, false, false, false, false);
    }


///////////////////////////////////////////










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
        // ShowRotorElectricityScript.Instance.StartElectricCurrent('A');

        // enigmaMachine.EnableBlackCover(false, false, true, false);
        // enigmaMachine.EnableKey(true, true, true, false);

        if (AnimationHandlerScript.Instance.ReturnWoodenLidState()) {
            AddToQueue("P01_INTRO_FirstInteraction1");
            AddToQueue("P01_INTRO_FirstInteraction2");
            AddToQueue("P01_INTRO_FirstInteraction3");
            nextFunction = P01_INTRO_FirstInteraction;
            dialogueManagerScript.newDialogue = true;
            print("MOVING TO INTERACTION");
            // MeldeblockUIScript.Instance.ShowMessage("STARTING HEADER AAAAAAAAAAAA AAAAAAAAAA AAAAAAAAAAA VVVVVVVVVVVVVVVVV BBBBBBBBBBB", "Some body here");
            // MeldeblockUIScript.Instance.ShowMessageCSV("P01_INTRO_HEADER_TypeInstruction", "P01_INTRO_BODY_TypeInstruction1");
            // storyHelper.HelperAllKeys(true);
        }
    }

    private bool P01firstInteractionSetup = false;

    private void P01_INTRO_FirstInteraction()
    {
        if (!P01firstInteractionSetup)
        {
            MeldeblockUIScript.Instance.ShowMessageCSV("P01_INTRO_HEADER_TypeInstruction", "P01_INTRO_BODY_TypeInstruction1");
            P01firstInteractionSetup = true;
        }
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
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P01_INTRO_HEADER_TypeInstruction", "P01_INTRO_BODY_TypeInstruction2");
            enigmaMachine.EnableKey(false, false, false, false);
            nextFunction = P01_INTRO_PowerOff_PS;
            dialogueManagerScript.newDialogue = true;
        }
        // if (dialogueManagerScript.newDialogue)
        // {
        //     storyHelper.HelperAllKeys(false);
        // }
    } 

    private bool P01powerOffSetup = false;

    private void P01_INTRO_PowerOff_PS()
    {
        // storyHelper.HelperKeySingle('A');
        if (!P01powerOffSetup)
        {
            storyHelper.HelperPowerLever(true, true);
            enigmaMachine.EnableBlackCover(false, false, true, false);
            virtualCamera.ActivateCameraPowerKnob();
            P01powerOffSetup = true;
        }
        if (dialogueManagerScript.clicked && GameManagerScript.Instance.powerOn) {
            AddToQueue("P01_INTRO_PowerOff_PS3");
            nextFunction = P01_INTRO_KeyPressing;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            storyHelper.HelperPowerLever(false);
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P01_INTRO_HEADER_TypeInstruction", "P01_INTRO_BODY_TypeInstruction1");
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
    public char P02heldDownLetter = ' ';

    private bool P02typeSetup = false;
    private void P02_TYPING_WriteWord()
    {

        if (!P02typeSetup)
        {
            TextBoxManagerScript.Instance.UpdateEncryptionTextBox(true);
            TextBoxManagerScript.Instance.SetPlainText("KLAPPE");
            P02typeSetup = true;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P02_TYPING_HEADER_TypingKLAPPE", "P02_TYPING_BODY_TypingKLAPPE");
        }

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
            TextBoxManagerScript.Instance.AddColourCipherText(((char)(GameManagerScript.Instance.FindEncryptedText(KLAPPEarray.Peek().ToString())+'A')).ToString());
            TextBoxManagerScript.Instance.IncrementColourPlainText(1);
            dialogueTextScript.HideDialogueBox();
            if (lastLetter == KLAPPEarray.Peek())
            {
                P02heldDownLetter = lastLetter;
                enigmaMachine.EnableKey(false, false, false, false);
                enigmaMachine.EnableSingleKey(P02heldDownLetter, true, true);
                lastLetter = KLAPPEarray.Dequeue();
                AddToQueue("P02_TYPING_CompleteAction1");
                AddToQueue("P02_TYPING_CompleteAction2");
                AddToQueue("Pause");
                dialogueManagerScript.cutInDialogue = true;
                currentFunction = P02_TYPING_LastLetter;
                P02_TYPING_LastLetter();
                return;
            }
            lastLetter = KLAPPEarray.Dequeue();
        }

        LetterClicked = KeyInputManagerScript.Instance.keyHeldDownList.Count > 0;

    }

    private bool P02lastLetterSetUp = false;

    private void P02_TYPING_LastLetter()
    {
        if (!P02lastLetterSetUp)
        {
            P02lastLetterSetUp = true;
            enigmaMachine.EnableSingleKey(P02heldDownLetter, true, true);
            dialogueManagerScript.clicked = false;
        }
        if (dialogueManagerScript.clicked)
        {
            enigmaMachine.EnableKey(true, true, true, false);
            enigmaMachine.EnableSingleKey(P02heldDownLetter, true, false);
        }
        // if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1) print($"{(char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') } and {KLAPPEarray.Peek()}");

        if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') == KLAPPEarray.Peek())
        {
            TextBoxManagerScript.Instance.AddColourCipherText(((char)(GameManagerScript.Instance.FindEncryptedText(KLAPPEarray.Peek().ToString())+'A')).ToString());
            TextBoxManagerScript.Instance.IncrementColourPlainText(1);
            print("MOVING TO LIFT LID");
            AddToQueue("P02_TYPING_CompleteAction3");
            AddToQueue("P03_MECHANISM_LiftLid1");
            AddToQueue("Pause");
            dialogueManagerScript.newDialogue = true;
            // TEMP changed the end position to encrypting last message
            // aaaaaaaaa
            nextFunction = P03_MECHANISM_OpenBlackCover;
            // nextFunction = P04_DEMO_SetUp;
            // nextFunction = P08_DECRYPT_Closing;

            MeldeblockUIScript.Instance.Hide();
        }
    }

/// Phase 3 Looking Inside BlackCover
///      private void P03_MECHANISM_

    private bool P03openCoverSetUP = false;

    private void P03_MECHANISM_OpenBlackCover()
    {
        if (!P03openCoverSetUP)
        {
            TextBoxManagerScript.Instance.UpdateEncryptionTextBox(false);
            P03openCoverSetUP = true;
            AnimationHandlerScript.Instance.UpdatePowerOnState();
            storyHelper.HelperBlackFlap(true, true);
            print("HELPER ENABLED");
        }

        print("IN LIFT LID");
        enigmaMachine.EnableBlackCover(true, false, false, false);
        virtualCamera.ActivateCameraBlackCoverFlapHigh();
        if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
            AddToQueue("P03_MECHANISM_LiftLid2");
            dialogueManagerScript.newDialogue = true;
            // CHANGED TEMP nextFunction to ending animation
            nextFunction = P03_MECHANISM_OpeningRotor;
            // nextFunction = P07_MORSE_Opening;
            // TEMP got rid of helper
            storyHelper.HelperBlackFlap(false);
            storyHelper.HelperRotor(true, true);
        }
    }

    private void P03_MECHANISM_PickRotorUp()
    {
        enigmaMachine.EnableRotors(true, true, true, false, false, false);
        if (PlayerPickUpScript.Instance.heldObject != null)
        {
            AddToQueue("P03_MECHANISM_PickingRotorUp");
            dialogueManagerScript.newDialogue = true;
            nextFunction = P03_MECHANISM_OpeningRotor;
        }
    }

    private RotorInteractScript rotorPickedUp;
    private bool openedRotor = false;
    private bool P03rotorPickedUpFlag = false;
    public GameObject notchGameObject;
    private void P03_MECHANISM_OpeningRotor()
    {
        enigmaMachine.EnableRotors(true, true, true, false, false, false);

        if (PlayerPickUpScript.Instance.heldObject != null && !P03rotorPickedUpFlag)
        {
            AddToQueue("P03_MECHANISM_PickingRotorUp");
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P03rotorPickedUpFlag = true;
            storyHelper.HelperRotor(false);
        }

        if (PlayerInteraction.Instance.currentInteractable != null && !openedRotor)
        {
            rotorPickedUp = PlayerInteraction.Instance.currentInteractable.gameObject.GetComponent<RotorInteractScript>();
            if (rotorPickedUp) print("CURRENTLY HOLDING ROTOR");
            if (rotorPickedUp && rotorPickedUp.open)
            {
                rotorPickedUp.StoryModeLock = true;
                PlayerInteraction.Instance.storyModeLock = true;
                openedRotor = true;
                AddToQueue("P03_MECHANISM_OpeningRotor1");
                // AddToQueue("P03_MECHANISM_OpeningRotor2");
                // AddToQueue("P03_MECHANISM_OpeningRotor3");
                currentFunction = P03_MECHANISM_RotorExplanation;
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
                // TEMP highlighting the notch
                // OutlineHelper.SetOutline(notchGameObject, Color.green);
                // ObjectFadeManager.FadeObject(notchGameObject, 2f);
            }
        }
    }

    private int P03rotorExplanationIndex = 2;

    private void P03_MECHANISM_RotorExplanation()
    {
        if (PlayerPickUpScript.Instance.sameObjectClicked)
        {
            dialogueManagerScript.clicked = false;
            return;
        }

        if (!dialogueManagerScript.clicked) return;

        if (P03rotorExplanationIndex == 2)
        {
            AddToQueue("P03_MECHANISM_OpeningRotor2");
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P03rotorExplanationIndex++;
        }
        else if (P03rotorExplanationIndex == 3)
        {
            AddToQueue("P03_MECHANISM_OpeningRotor3");
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P03rotorExplanationIndex++;
        }
        else if (P03rotorExplanationIndex == 4)
        {
            // Highlight the notch position
            dialogueManagerScript.clicked = false;
            P03rotorExplanationIndex++;
        }

        else if (P03rotorExplanationIndex == 5)
        {
            AddToQueue("P03_MECHANISM_OpeningRotor4");
            AddToQueue("P03_MECHANISM_OpeningRotor5");
            AddToQueue("P03_MECHANISM_OpeningRotor6");
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P03rotorExplanationIndex++;
        }
        else
        {
            AddToQueue("P03_MECHANISM_OpeningRotor7");
            nextFunction = P03_MECHANSIM_ActuatorBar;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
        }
    }


    private bool P03actuatorSetup = false;
    // TEMP changed actuator bar starting point
    private int P03actuatorInt = 1;
    // private int P03actuatorInt = 20;
    public GameObject ActuatorBar;
    [SerializeField] private GameObject pivotSupport;

    public GameObject LeftWoodenWall;
    public GameObject LeftBlackWall;


    private void P03_MECHANSIM_ActuatorBar()
    {

        if (rotorPickedUp) rotorPickedUp.StoryModeLock = false;
        PlayerInteraction.Instance.storyModeLock = false;
        if (PlayerPickUpScript.Instance.heldObject) return;
        enigmaMachine.EnableRotors(false, false, false, false, false, false);
        
        if (!dialogueManagerScript.clicked) return;
        
        if (!P03actuatorSetup)
        {
            print("A");
            AddToQueue("P03_MECHANISM_ActuatorBar1");
            AddToQueue("P03_MECHANISM_ActuatorBar2");
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P03actuatorSetup = true;
            return;
        }

        if (P03actuatorInt == 1)
        {
            ObjectFadeManager.FadeObject(LeftWoodenWall, fadeDuration, true);
            ObjectFadeManager.FadeObject(LeftBlackWall, fadeDuration, true);
            // declutterAnimator.AnimateUp(declutterAnimator.LiftUpForKeyPress);
            virtualCamera.ActivateCameraLeftSide(false);
            AddToQueue("P03_MECHANISM_ActuatorBar3");
            AddToQueue("P03_MECHANISM_ActuatorBar4");
        }
        else if (P03actuatorInt == 2)
        {
            // do the everything moving up animation here
            declutterAnimator.AnimateUp(declutterAnimator.rotor2);
            declutterAnimator.AnimateUp(declutterAnimator.rotor3);
            declutterAnimator.AnimateUp(declutterAnimator.reflector);
            // virtualCamera.ActivateActuatorBarLight(true);
            declutterAnimator.AnimateDown(declutterAnimator.actuatorBarLight);
            declutterAnimator.AnimateUp(declutterAnimator.RowKeysTop);
            declutterAnimator.AnimateUp(declutterAnimator.RowKeysMid);
            declutterAnimator.AnimateUp(declutterAnimator.RowKeysBot);
            declutterAnimator.AnimateUp(declutterAnimator.LiftUpForKeyPress);
            dialogueManagerScript.clicked = false;
            P03actuatorInt++;
            return;
        }
        else if (P03actuatorInt == 3)
        {
            if (declutterAnimator.CurrentlyInAnimation) return;
            AddToQueue("P03_MECHANISM_ActuatorBar5");

            AddToQueue("P03_MECHANISM_ActuatorBar6");
            // AddToQueue("P03_MECHANISM_ActuatorBar7");
        }
        else if (P03actuatorInt == 4)
        {
            OutlineManager.SetOutline(pivotSupport, highlightColour);
            virtualCamera.ActivateCameraPivotSupport();
            AddToQueue("P03_MECHANISM_ActuatorBar7");
            AddToQueue("P03_MECHANISM_ActuatorBar8");
        }

        else if (P03actuatorInt == 5)
        {
            OutlineManager.RemoveOutline(pivotSupport);
            virtualCamera.ActivateCameraLeftSide(true);
            AddToQueue("P03_MECHANISM_ActuatorBar9");
            AddToQueue("P03_MECHANISM_ActuatorBar10");
            AddToQueue("P03_MECHANISM_ActuatorBar11");
        }
        else if (P03actuatorInt == 6)
        {
            AddToQueue("P03_MECHANISM_ActuatorBar12");
            OutlineManager.SetOutline(ActuatorBar, highlightColour);
        }

        else if (P03actuatorInt == 7)
        {
            AddToQueue("P03_MECHANISM_ActuatorBar13");
            enigmaMachine.EnableSingleKey('A', true, true);
            storyHelper.HelperKeySingle('A', true, true);
        }
        else if (P03actuatorInt == 8)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) return;
            AddToQueue("P03_MECHANISM_ActuatorBar14");
            storyHelper.HelperKeySingle('A', false, false);
        }
        else if (P03actuatorInt == 9)
        {
            KeyInputManagerScript.Instance.KeyRelease("A");
            enigmaMachine.EnableSingleKey('A', false, false);
            P03actuatorInt++;
            return;
        }
        else if (P03actuatorInt == 10)
        {
            if (!KeyInputManagerScript.Instance.noKeyPressed) 
            {
                KeyInputManagerScript.Instance.KeyRelease("A");
                enigmaMachine.EnableSingleKey('A', false, false);
                return;
            }
            AddToQueue("P03_MECHANISM_ActuatorBar15");
            enigmaMachine.EnableSingleKey('A', true, true);
            storyHelper.HelperKeySingle('A', true, true);
        }

        else if (P03actuatorInt == 11)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) return;
            AddToQueue("P03_MECHANISM_ActuatorBar16");
            AddToQueue("P03_MECHANISM_ActuatorBar17");
            storyHelper.HelperKeySingle('A', false, false);
        }
        else if (P03actuatorInt == 12)
        {
            virtualCamera.ActivateCameraZoomInKeyBase();
            dialogueManagerScript.clicked = false;
            P03actuatorInt++;
            return;
        }
        else if (P03actuatorInt == 13)
        {
            AddToQueue("P03_MECHANISM_ActuatorBar18");
            enigmaMachine.EnableSingleKey('Q', true, true);
            storyHelper.HelperKeySingle('Q', true, true);
        }
        else if (P03actuatorInt == 14)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count <= 1) return;
            storyHelper.HelperKeySingle('Q', false, false);
            AddToQueue("P03_MECHANISM_ActuatorBar19");
            AddToQueue("P03_MECHANISM_ActuatorBar20");
            AddToQueue("P03_MECHANISM_ActuatorBar21");
        }
        else if (P03actuatorInt == 15)
        {
            KeyInputManagerScript.Instance.KeyRelease("A");
            KeyInputManagerScript.Instance.KeyRelease("Q");
            virtualCamera.ActivateCameraRotorLeftSide();
            AddToQueue("P03_MECHANISM_ActuatorBar22");
        }        
        else if (P03actuatorInt == 16)
        {
            AddToQueue("P03_MECHANISM_ActuatorBar23");
        }
        else if (P03actuatorInt == 17)
        {
            enigmaMachine.EnableSingleKey('A', true, true);
            KeyInputManagerScript.Instance.KeyPress("A");
            dialogueManagerScript.clicked = false;
            P03actuatorInt++;
            return;
        }
        else if (P03actuatorInt == 18)
        {
            AddToQueue("P03_MECHANISM_ActuatorBar24");
        }
        else if (P03actuatorInt == 19)
        {
            enigmaMachine.EnableSingleKey('Q', true, true);
            KeyInputManagerScript.Instance.KeyPress("Q");
            dialogueManagerScript.clicked = false;
            P03actuatorInt++;
            return;
        }
        else if (P03actuatorInt == 20)
        {
            AddToQueue("P03_MECHANISM_ActuatorBar25");
            AddToQueue("P03_MECHANISM_ActuatorBar26");            
        }

        else if (P03actuatorInt == 21) 
        {
            KeyInputManagerScript.Instance.KeyRelease("A");
            KeyInputManagerScript.Instance.KeyRelease("Q");
            enigmaMachine.EnableSingleKey('A', false, false);
            enigmaMachine.EnableSingleKey('Q', false, false);
            OutlineManager.RemoveOutline(ActuatorBar);
            AddToQueue("P03_MECHANISM_ActuatorBar27");
            nextFunction = P03_MECHANISM_RatchetPrep;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            return;
        }
        else
        {
            return;
        }

        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        P03actuatorInt++;
    }





    private void P03_MECHANISM_RatchetPrep()
    {
        // enigmaMachine.EnableWoodenBox(true, false);
        // enigmaMachine.EnableBlackCover(true, false, false, false);
        // enigmaMachine.EnableRotors(true, true, true, false, false, false);
        if (rotorPickedUp) rotorPickedUp.StoryModeLock = false;
        PlayerInteraction.Instance.storyModeLock = false;
        if (PlayerPickUpScript.Instance.heldObject == null && dialogueManagerScript.clicked)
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
    [SerializeField] float fadeDuration = 3f;


    private int rachetMechanismIndex = 1;
    private bool keyPress2 = false;
    public GameObject pawlRight;
    public GameObject indexWheelRight;
    public GameObject middleRotor;
    public GameObject pawlMiddle;
    public GameObject indexWheelMiddle;
    public GameObject sphereForNotch;
    public GameObject indexWheelLeft;

    public bool P03RatchetSetup = false;
    private void P03_MECHANISM_Ratchet()
    {
        // ObjectFader.FadeIn(woodenBoxBack);
        // ObjectFader.FadeIn(blackBoxBack);
        ObjectFadeManager.FadeObject(woodenBoxBack, fadeDuration, true);
        ObjectFadeManager.FadeObject(blackBoxBack, fadeDuration, true);
        // woodenBoxBack.SetActive(false);
        // blackBoxBack.SetActive(false);
        if (!P03RatchetSetup)
        {
            // OutlineManager.SetOutline(pawlRight, highlightColour);
            // OutlineManager.SetOutline(indexWheelRight, highlightColour);
            virtualCamera.ActivateCameraRatchetAndPawl();
            virtualCamera.ActivateCameraRatchetAndPawlLight(true);
            virtualCamera.ActivateCameraReflectorLight(true);
            virtualCamera.ActivateCameraMiddleRotorLight(true); 
            ObjectFadeManager.FadeInObject(LeftWoodenWall);
            ObjectFadeManager.FadeInObject(LeftBlackWall);
            // declutterAnimator.AnimateDown(declutterAnimator.rotor2);
            P03RatchetSetup = true;
            // declutterAnimator.AnimateUp(declutterAnimator.actuatorBarLight);

        }
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 0 && rachetMechanismIndex == 4)
        {
            keyPress2 = true;
            print("PRESSED WHEN TOLD TO PRESS");
        }
        if (dialogueManagerScript.clicked || (keyPress2 && rachetMechanismIndex == 4))
        {
            // ActuatorBarScript.Instance.storyModeLock = true;
            if (rachetMechanismIndex == 1)
            {
                AddToQueue("P03_MECHANISM_Ratchet1");
                AddToQueue("P03_MECHANISM_Ratchet2");
                dialogueManagerScript.cutInDialogue = true;
            }

            // rachetMechanismIndex == 
            else if (rachetMechanismIndex == 2)
            {
                AddToQueue("P03_MECHANISM_Ratchet3");
                AddToQueue("P03_MECHANISM_Ratchet4");
                AddToQueue("P03_MECHANISM_Ratchet5");
                OutlineManager.SetOutline(pawlRight, highlightColour);
                dialogueManagerScript.cutInDialogue = true;

            }
            else if (rachetMechanismIndex == 3)
            {
                AddToQueue("P03_MECHANISM_Ratchet6");
                AddToQueue("P03_MECHANISM_Ratchet7");
                OutlineManager.SetOutline(indexWheelRight, highlightColour);
                dialogueManagerScript.cutInDialogue = true;

            }
            else if (rachetMechanismIndex == 4)
            {
                AddToQueue("P03_MECHANISM_Ratchet8");
                ActuatorBarScript.Instance.storyModeLock = true;
                if (!keyPress2) 
                {
                    KeyInputManagerScript.Instance.KeyPress("A");
                }
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 5)
            {
                AddToQueue("P03_MECHANISM_Ratchet9");
                AddToQueue("P03_MECHANISM_Ratchet10");
                print("3");
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 6)
            {
                ActuatorBarScript.Instance.storyModeLock = false;
                KeyInputManagerScript.Instance.KeyRelease("A");
                // New Camera Here;
                virtualCamera.ActivateCameraMiddleRotorZoomedOut();
                ObjectFadeManager.FadeObject(indexWheelLeft);
                OutlineManager.RemoveOutline(pawlRight);
                OutlineManager.RemoveOutline(indexWheelRight);
                declutterAnimator.AnimateDown(declutterAnimator.rotor2);
                OutlineManager.SetOutline(middleRotor, highlightColour);
                AddToQueue("P03_MECHANISM_Ratchet11");
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 7) {
                if (declutterAnimator.CurrentlyInAnimation) {
                    dialogueManagerScript.clicked = false;
                    return;
                }
                AddToQueue("P03_MECHANISM_Ratchet12");
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 8) {
                KeyInputManagerScript.Instance.KeyPress("A");
                AddToQueue("P03_MECHANISM_Ratchet13");
                AddToQueue("P03_MECHANISM_Ratchet14");
                AddToQueue("P03_MECHANISM_Ratchet15");
                // GameManagerScript.Instance.ReturnRotor(1).rotorScript.SpinRotorToNotch();
                dialogueManagerScript.cutInDialogue = true;
                print("4");
            }

            // Change here

            else if (rachetMechanismIndex == 9)
            {
                AddToQueue("P03_MECHANISM_Ratchet16");
                AddToQueue("P03_MECHANISM_Ratchet17");
                OutlineManager.RemoveOutline(middleRotor);
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 10)
            {
                // KeyInputManagerScript.Instance.KeyRelease("A");
                virtualCamera.ActivateCameraMiddleRotor();
                ObjectFadeManager.FadeInObject(indexWheelLeft);
                AddToQueue("P03_MECHANISM_Ratchet18");
                AddToQueue("P03_MECHANISM_Ratchet19");
                OutlineManager.SetOutline(sphereForNotch, highlightColour);
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 11)
            {
                GameManagerScript.Instance.ReturnRotor(1).rotorScript.SpinRotorToNotch();
                print("9876 SPINNING WHEEL");
                AddToQueue("P03_MECHANISM_Ratchet20");
                // AddToQueue("P03_MECHANISM_Ratchet6");
                // dialogueManagerScript.cutInDialogue = true;
                OutlineManager.SetOutline(pawlMiddle, highlightColour);
                OutlineManager.SetOutline(indexWheelMiddle, highlightColour);
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 12)
            {
                if (GameManagerScript.Instance.ReturnRotor(1).rotorScript.correctingAngle)
                {
                    dialogueManagerScript.clicked = false;
                    return;
                }
                print("9876 FINISHED SPINNING WHEEL");
                KeyInputManagerScript.Instance.KeyRelease("A");
                // ActuatorBarScript.Instance.storyModeLock = false;
            }

            else if (rachetMechanismIndex == 13)
            {
                KeyInputManagerScript.Instance.KeyPress("A");
                AddToQueue("P03_MECHANISM_Ratchet21");
                AddToQueue("P03_MECHANISM_Ratchet22");
                dialogueManagerScript.cutInDialogue = true;
            }
            
            // Change here

            else if (rachetMechanismIndex == 14)
            {
                KeyInputManagerScript.Instance.KeyRelease("A");
                OutlineManager.RemoveOutline(sphereForNotch);
                OutlineManager.RemoveOutline(pawlMiddle);
                OutlineManager.RemoveOutline(indexWheelMiddle);
            }
            else if (rachetMechanismIndex == 15)
            {
                AddToQueue("P03_MECHANISM_Ratchet23");
                virtualCamera.ActivateCameraThirdRotor();
                dialogueManagerScript.cutInDialogue = true;
            }

            else if (rachetMechanismIndex == 16)
            {
                declutterAnimator.AnimateDown(declutterAnimator.rotor3);
                AddToQueue("P03_MECHANISM_Ratchet24");
                AddToQueue("P03_MECHANISM_Ratchet25");
                dialogueManagerScript.cutInDialogue = true;
            }
            else if (rachetMechanismIndex == 17)
            {
                if (declutterAnimator.CurrentlyInAnimation) return;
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
    public GameObject reflector;
    [SerializeField] private GameObject[] indexWheelToDisappear;
    
    private void SetIndexWheelEnabled(bool activate)
    {
        foreach (GameObject indexWheel in indexWheelToDisappear)
        {
            if (activate)
            {
                ObjectFadeManager.FadeInObject(indexWheel);
                
            }
            else
            {
                ObjectFadeManager.FadeObject(indexWheel);                
            }
        }
    }

    private void P03_MECHANISM_Reflector()
    {
        if (dialogueManagerScript.clicked)
        {
            if (reflectorMechanismIndex == 1)
            {
                print("MOVING TO ROTOR CAMERA");
                virtualCamera.ActivateCameraReflector();
                declutterAnimator.AnimateDown(declutterAnimator.reflector);
                SetIndexWheelEnabled(false);
                // OutlineManager.SetOutline(reflector, highlightColour);
            }

            else if (reflectorMechanismIndex == 2)
            {
                AddToQueue("P03_MECHANISM_Reflector2");
                ShowRotorElectricityScript.Instance.StartWireAnimation();
            }
            else if (reflectorMechanismIndex == 3)
            {
                AddToQueue("P03_MECHANISM_Reflector3");
            }
            else if (reflectorMechanismIndex == 4)
            {
                AddToQueue("P03_MECHANISM_Reflector4");
                AddToQueue("P03_MECHANISM_Closing1");
                // OutlineManager.RemoveOutline(reflector);
                declutterAnimator.AnimateDown(declutterAnimator.RowKeysTop);
                declutterAnimator.AnimateDown(declutterAnimator.RowKeysMid);
                declutterAnimator.AnimateDown(declutterAnimator.RowKeysBot);
                declutterAnimator.AnimateUp(declutterAnimator.actuatorBarLight);   
                nextFunction = P03_MECHANISM_Closing;
                dialogueManagerScript.newDialogue = true;
                dialogueManagerScript.clicked = false;
                SetIndexWheelEnabled(true);
                return;
            }
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            reflectorMechanismIndex++;
        }
    }

    private int mechanismClosingIndex = 1;
    private bool P03closingAnimationStop = true;
    private bool P03animateDownSet = false;
    private void P03_MECHANISM_Closing()
    {
        virtualCamera.ActivateCameraBlackCoverFlap();
        // woodenBoxBack.SetActive(true);
        // blackBoxBack.SetActive(true);
        ObjectFadeManager.FadeInObject(woodenBoxBack, fadeDuration);
        ObjectFadeManager.FadeInObject(blackBoxBack, fadeDuration);
        if (dialogueManagerScript.clicked && mechanismClosingIndex == 1)
        {
            AddToQueue("P03_MECHANISM_Closing2");
            ShowRotorElectricityScript.Instance.StopWireAnimation();
            mechanismClosingIndex++;
            // TEMP activate black cover
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            declutterAnimator.AnimateDown(declutterAnimator.LiftUpForKeyPress);
            P03animateDownSet = true;
            return;
        }
        if (declutterAnimator.CurrentlyInAnimation || !P03animateDownSet) return;

        print("DECLUTTER FINISHED");

        if (P03closingAnimationStop)
        {
            storyHelper.HelperBlackFlap(true);
            enigmaMachine.EnableBlackCover(true, false, false, false);
            P03closingAnimationStop = false;
        }
        if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            storyHelper.HelperBlackFlap(false);
            enigmaMachine.EnableBlackCover(false, false, false, false);
            // virtualCamera.ActivateActuatorBarLight(false);
            AddToQueue("P03_MECHANISM_Closing3");
            nextFunction = P04_DEMO_SetUp;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            virtualCamera.ActivateCameraRatchetAndPawlLight(false);
            virtualCamera.ActivateCameraReflectorLight(false);
            virtualCamera.ActivateCameraMiddleRotorLight(false);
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
        // enigmaMachine.EnableWoodenBox(true, false);
        enigmaMachine.EnableBlackCover(true, true, true, false);
        enigmaMachine.EnableKey(true, true, true, true);
        enigmaMachine.EnableRotors(true, true, true, true, true, true);
        enigmaMachine.EnableKeySheet(true);
        rotorLPositionMOVING = WETTER_COMBINATION_THIRD;
        rotorMPositionMOVING = WETTER_COMBINATION_SECON;
        rotorRPositionMOVING = WETTER_COMBINATION_FIRST;

        TextBoxManagerScript.Instance.UpdateEncryptionTextBox(true);
        TextBoxManagerScript.Instance.SetPlainText("WETTER");

        currentFunction = P04_DEMO_TypingWETTERMistakes;
        P04_DEMO_TypingWETTERMistakes();
    }


    private bool zoomIntoPowerKnob = false;
    private bool printedBatteryOff3 = false;
    private bool correctingRotor = false;

    private void P04_DEMO_TypingWETTERMistakes()
    {
        // Power state
        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraBlackCoverFlap.Priority) 
            enigmaMachine.EnableBlackCover(false, true, !GameManagerScript.Instance.powerOn, false);
        else 
            enigmaMachine.EnableBlackCover(true, true, !GameManagerScript.Instance.powerOn, false);
        if (!AnimationHandlerScript.Instance.ReturnReflectorState())
        {
            enigmaMachine.EnableBlackCover(false, false, false, false);
        }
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
            if (dialogueManagerScript.clicked && !GameManagerScript.Instance.powerOn)
            {
                virtualCamera.ActivateCameraPowerKnob();
                dialogueManagerScript.clicked = false;
                enigmaMachine.EnableBlackCover(false, false, true, false);
                storyHelper.HelperPowerLever(true);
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
                storyHelper.HelperPowerLever(false);
            }
        }

        if (!GameManagerScript.Instance.powerOn || KeyInputManagerScript.Instance.noKeyPressed) return;

        if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, WETTER_COMBINATION_THIRD, WETTER_COMBINATION_SECON, WETTER_COMBINATION_FIRST+1) && !correctingRotor)
        {
            AddToQueue("P04_DEMO_EverythingWrong1");
            nextFunction = P04_DEMO_CorrectingRotorDialogue;
            correctingRotor = true;
            print("Rotor not correct");
        }
        else
        {
            AddToQueue("P04_DEMO_CorrectRotorFirstTry");
            dialogueManagerScript.cutInDialogue = true;
            currentFunction = P04_DEMO_EncryptingWETTER;
            P04_DEMO_EncryptingWETTER();
            dialogueManagerScript.clicked = false;
            return;
        }
        dialogueManagerScript.newDialogue = true;
        dialogueManagerScript.clicked = false;
    }

    private bool rotorPositionsCorrect = false;

    private bool CorrectRotorPosition(string rotorL, string rotorM, string rotorR, int rotorLPosition, int rotorMPosition, int rotorRPosition)
    {
        rotorPositionsCorrect = false;
        RotorMasterScript rotor1 = GameManagerScript.Instance.ReturnRotor(1);
        RotorMasterScript rotor2 = GameManagerScript.Instance.ReturnRotor(2);
        RotorMasterScript rotor3 = GameManagerScript.Instance.ReturnRotor(3);
        print($"0909090 {rotor3.rotorName} {rotorL} {rotor2.rotorName} {rotorM} {rotor1.rotorName} {rotorR}");
        if (rotor3.rotorName != rotorL || rotor2.rotorName != rotorM || rotor1.rotorName != rotorR)
        {
            print("FAILED ROTOR NAME");
            return false;
        }
        rotorPositionsCorrect = true;
        int rotor1Position = rotor1.GetComponent<RotorScript>().rotorValue;
        int rotor2Position = rotor2.GetComponent<RotorScript>().rotorValue;
        int rotor3Position = rotor3.GetComponent<RotorScript>().rotorValue;
        print($"0909090 {rotor3Position} {rotorLPosition} {rotor2Position} {rotorMPosition} {rotor1Position} {rotorRPosition}");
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
    private bool P04holdingSheet = false;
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
        }
        else if (correctingRotorIndex == 4)
        {
            enigmaMachine.EnableKeySheet(true); 
            storyHelper.HelperPinkSheet(true, true);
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
            storyHelper.HelperPinkSheet(false);
            AddToQueue("P04_DEMO_EverythingWrong6");
        }
        else if (correctingRotorIndex == 7)
        {
            if (!PlayerPickUpScript.Instance.heldObject)
            {
                correctingRotorIndex++;
                return;
            }
            else
            {
                AddToQueue("P04_DEMO_EverythingWrong7");
            }
        }
        else if (correctingRotorIndex == 8)
        {
            if (PlayerPickUpScript.Instance.heldObject) {
                P04holdingSheet = true;
                return;
            }
            enigmaMachine.EnableKeySheet(false);
            AddToQueue("P04_DEMO_EverythingWrong8");
        }
        else if (correctingRotorIndex == 9)
        {
            virtualCamera.ActivateCameraSpareRotor();
            AddToQueue("P04_DEMO_EverythingWrong9");
        }
        else if (correctingRotorIndex == 10)
        {
            AddToQueue("P04_DEMO_EverythingWrong10");
        }
        else if (correctingRotorIndex == 11)
        {
            virtualCamera.ActivateCameraRotorWindowLeft();
            AddToQueue("P04_DEMO_EverythingWrong11");
        }
        else if (correctingRotorIndex == 12)
        {
            AddToQueue("P04_DEMO_EverythingWrong12");
        }
        else if (correctingRotorIndex == 13)
        {
            virtualCamera.ActivateCameraOverall();
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_RotorSettings", "P04_DEMO_BODY_RotorSettings1");
            AddToQueue("P04_DEMO_EverythingWrong13");
            nextFunction = P04_DEMO_CorrectingRotor;
            dialogueManagerScript.cutInDialogue = false; 
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            return;
        }
        correctingRotorIndex++;
        dialogueManagerScript.cutInDialogue = true;
    } 

    private enum P04HelperState
    {
        NeedToOpenFlap,
        NeedToCloseClosed,
        NeedToSwapRotors,
        CurrentlySwappingRotors,
        SwappedRotorsCorrectly,
        RotorWindowNeedsOpening,
        InRotorWindow,

    }

    private P04HelperState P04HelperPreviousState;
    private P04HelperState P04HelperCurrentState;
    private bool P04printedFirstDialogue = false;

    public void P04_DEMO_CorrectingRotor()
    {

        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraBlackCoverFlap.Priority)
        {

            enigmaMachine.EnableBlackCover(false, true, false, false);  
            enigmaMachine.EnableRotors(rotorMWrong, true, rotorLWrong, true, rotorRWrong, false);
            P04HelperCurrentState = P04HelperState.InRotorWindow;
            if (P04HelperPreviousState != P04HelperCurrentState)
            {
                // storyHelper.HelperBlackFlap(false);
                // storyHelper.HelperRotorWindow(true, true);
                storyHelper.HelperRotorWindow(false);
            }    
        }
        else
        {
            if (!AnimationHandlerScript.Instance.ReturnReflectorState())
            {
                enigmaMachine.EnableBlackCover(false, false, false, false);
                enigmaMachine.EnableRotors(true, true, true, true, true, true);
                if (rotorPositionsCorrect)
                {
                    P04HelperCurrentState = P04HelperState.SwappedRotorsCorrectly;
                    if (P04HelperPreviousState != P04HelperCurrentState)
                    {
                        storyHelper.HelperReflectorHolder(true, true);
                    }
                    // storyHelper.HelperReflectorHolder(true, true);
                }
                else
                {
                    // storyHelper.HelperReflectorHolder(false);
                    P04HelperCurrentState = P04HelperState.CurrentlySwappingRotors;
                    if (P04HelperPreviousState != P04HelperCurrentState)
                    {
                        storyHelper.HelperReflectorHolder(false);
                    }
                }
            }
            else
            {
                if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
                {
                    // Black flap open
                    if (rotorPositionsCorrect)
                    {
                        // rotors are positioned correctly
                        enigmaMachine.EnableBlackCover(true, false, false, false);
                        enigmaMachine.EnableRotors(true, true, true, true, true, false);      
                        P04HelperCurrentState = P04HelperState.NeedToCloseClosed;
                        if (P04HelperPreviousState != P04HelperCurrentState)
                        {
                            storyHelper.HelperBlackFlap(true, true);
                            storyHelper.HelperReflectorHolder(false);
                        }      
                    }
                    else
                    {
                        // Rotors positioned incorrectly
                        enigmaMachine.EnableBlackCover(false, false, false, false);
                        // storyHelper.HelperBlackFlap(false);
                        // storyHelper.HelperReflectorHolder(true, true);
                        enigmaMachine.EnableRotors(true, true, true, true, true, true);
                        P04HelperCurrentState = P04HelperState.NeedToSwapRotors;
                        if (P04HelperPreviousState != P04HelperCurrentState)
                        {
                            storyHelper.HelperBlackFlap(false);
                            storyHelper.HelperReflectorHolder(true, true);
                        }
                    }
                }
                else
                {
                    if (rotorPositionsCorrect)
                    {
                        enigmaMachine.EnableBlackCover(false, true, false, false);
                        // storyHelper.HelperRotorWindow(true, true);
                        enigmaMachine.EnableRotors(false, false, false, false, false, false);
                        P04HelperCurrentState = P04HelperState.RotorWindowNeedsOpening;
                        if (P04HelperPreviousState != P04HelperCurrentState)
                        {
                            storyHelper.HelperBlackFlap(false);
                            storyHelper.HelperRotorWindow(true, true);
                        }      
                    }
                    else
                    {
                        P04HelperCurrentState = P04HelperState.RotorWindowNeedsOpening;
                        enigmaMachine.EnableBlackCover(true, false, false, false);
                        // storyHelper.HelperBlackFlap(true, true);
                        if (P04HelperPreviousState != P04HelperCurrentState)
                        {
                            storyHelper.HelperBlackFlap(true, true);
                            storyHelper.HelperReflectorHolder(false);
                        }
                        // storyHelper.HelperReflectorHolder(false);

                        
                    }
                }
            }
        }
        P04HelperPreviousState = P04HelperCurrentState;

        enigmaMachine.EnableKeySheet(true);
        
        if (CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, WETTER_COMBINATION_THIRD, WETTER_COMBINATION_SECON, WETTER_COMBINATION_FIRST))
        {
            storyHelper.HelperRotorWindow(true, true);
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            if (!P04printedFirstDialogue) {
                AddToQueue("P04_DEMO_CorrectRotorAfterTold1");
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
                P04printedFirstDialogue = true;
            }
            if (virtualCamera.cameraRotorWindow.Priority < virtualCamera.cameraKeyBoard.Priority)
            {
                AddToQueue("P04_DEMO_CorrectRotorAfterTold2");
                nextFunction = P04_DEMO_EncryptingWETTER;
                dialogueManagerScript.newDialogue = true;
                dialogueManagerScript.clicked = false;
                storyHelper.HelperRotorWindow(false);
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_EncryptWETTER", "P04_DEMO_BODY_EncryptWETTER");
            }
        }
    }

    private bool P004MultipleLetterDown = false;
    private bool P004WrongLetterDown = false;
    private bool P004LetterClicked = false;


    // private Queue<char> WETTERarray = new Queue<char> (new[] {'W', 'E', 'T', 'T', 'E', 'R'});
    // // private Queue<char> WETTERarray = new Queue<char>();
    // public char P04lastLetter = ' ';
    // // private bool RotorRewindTaskShown = false;
    private bool P04encryptSetup = false;

    private string WETTERstring = "WETTER";
    private int WETTERindex = 0;
    private bool WETTERcorrectKey = false;
    private bool WETTERwrongKey = false;
    private bool WETTERwrongDialogue = false;
    private bool WETTERstillOnRotorWindow = false;

    private int chatterIndex = 2;

    public void P04_DEMO_EncryptingWETTER()
    {
        if (!P04encryptSetup)
        {
            storyHelper.HelperPowerLever(false);
            storyHelper.HelperRotorWindow(false);
            storyHelper.HelperReflectorHolder(false);
            storyHelper.HelperBlackFlap(false);
            enigmaMachine.EnableKey(true, true, true, false);
            P04encryptSetup = true;
        }

        if (WETTERstillOnRotorWindow)
        {
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
            {
                SetWindowPulse(true);
                enigmaMachine.EnableBlackCover(false, true, false, false);
            }
            else
            {
                WETTERstillOnRotorWindow = false;
                SetWindowPulse(false);
                enigmaMachine.EnableBlackCover(false, false, false, false);
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_EncryptWETTER", "P04_DEMO_BODY_EncryptWETTER");
            }
            return;
        }

        if (KeyInputManagerScript.Instance.noKeyPressed)
        {
            if (WETTERwrongKey)
            {
                if (!WETTERwrongDialogue)
                {
                    P04wrongLetterDialogue();
                    WETTERwrongDialogue = true;
                }
                WETTERwrongKey = WrongInput(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING);
                if (!WETTERwrongKey)
                {
                    WETTERstillOnRotorWindow = true;
                    WETTERwrongDialogue = false;
                }
            }
            else if (WETTERcorrectKey)
            {
                WETTERindex++;
                if (WETTERindex == (chatterIndex-1))
                {
                    StartCoroutine(ExplosionSequence());
                }
                else if (WETTERindex == chatterIndex)
                {
                    P04smallTalk_Part1();
                }
                else if (WETTERindex == (chatterIndex+1))
                {
                    StartCoroutine(ExplosionSequence());
                }
                else if (WETTERindex == (chatterIndex+2))
                {
                    P04smallTalk_Part2();
                }
                SetNewRotorPosition();
                WETTERcorrectKey = false;
            }
        }

        if (WETTERindex >= WETTERstring.Length)
        {
            // finish ehre
            print("Completed WETTER");
            AddToQueue("P04_DEMO_Complete");
            AddToQueue("P05_PLUG_Opening1");
            nextFunction = P05_PLUGBOARD_Intro;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            MeldeblockUIScript.Instance.Hide();
            return;
        }

        if (WETTERcorrectKey || WETTERwrongKey) return;
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 0)
        {
            char character;
            foreach(Char characterInt in KeyInputManagerScript.Instance.keyHeldDownList)
            {
                character = (char)(characterInt + 'A');
                if (character == WETTERstring[WETTERindex])
                {
                    WETTERcorrectKey = true;
                    AddToCipherText(WETTERstring[WETTERindex], true, false);
                    return;
                }
            }
            WETTERwrongKey = true;
        }

    }

    private void P04wrongLetterDialogue()
    {
        AddToQueue("P02_TYPING_WrongLetter");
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
        dialogueManagerScript.cutInDialogue = true;
    }

    private void P04smallTalk_Part1()
    {
        AddToQueue("P04_DEMO_chatter1");
        AddToQueue("P04_DEMO_chatter2");
        AddToQueue("P04_DEMO_chatter3");
        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        enigmaMachine.DisableAllInteractable();
        P04encryptSetup = false;
    }

    private void P04smallTalk_Part2()
    {
        AddToQueue("P04_DEMO_chatter4");
        AddToQueue("P04_DEMO_chatter5");
        AddToQueue("P04_DEMO_chatter6");
        AddToQueue("P04_DEMO_chatter7");
        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        enigmaMachine.DisableAllInteractable();
        P04encryptSetup = false;
    }

    private bool WindowPulseState = false;
    private void SetWindowPulse(bool newState=false, bool checkCameraOnWindow=false, bool checkCameraOnOKeyBoard=false)
    {
        // checkCameraOnWindow will only light up the window when the camera is not on the window
        // checkCameraOnKeyBoa will only light up the window when the camera is not on the Keyboard

        if (checkCameraOnWindow)
        {
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
            {
                WindowPulseState = false;
                print("WINDOW PULSE IS FALSE");
            }
            else
            {
                WindowPulseState = true;
                print("WINDOW PULSE IS TRUE");
            }
            storyHelper.HelperRotorWindow(WindowPulseState);  
            return;
        }
        else if (checkCameraOnOKeyBoard)
        {
            if (virtualCamera.cameraRotorWindow.Priority < virtualCamera.cameraKeyBoard.Priority)
            {
                WindowPulseState = false;
                print("WINDOW PULSE IS FALSE");
            }
            else
            {
                WindowPulseState = true;
                print("WINDOW PULSE IS TRUE");
            }
            storyHelper.HelperRotorWindow(WindowPulseState);  
            return;
        }
        else
        {
            WindowPulseState = newState;
        }
            print($"WINDOW PULSE IS {WindowPulseState}");
        storyHelper.HelperRotorWindow(WindowPulseState);  
    }


    private bool P05IntroSetUP = false;

    private void P05_PLUGBOARD_Intro()
    {
        if (!P05IntroSetUP)
        {
            TextBoxManagerScript.Instance.UpdateEncryptionTextBox(false);
            P05IntroSetUP = true;
        }
        // print("IN PLUGBOARD INTRO");
        enigmaMachine.EnableWoodenBox(false, true);
        if (dialogueManagerScript.clicked)
        {
            AddToQueue("P05_PLUG_Opening2");
            nextFunction = P05_PLUGBOARD_ExplanationBefore;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;

            // TEMP change rotor moving position
            // rotorLPositionMOVING = 1;
            // rotorMPositionMOVING = 1;
            // rotorRPositionMOVING = 1;
        }
    }

    private int P05ExplanationBeforeInt = 1;
    private bool P05ActivateKeyA = false;
    private bool P05ActivateKeyB = false;
    private void P05_PLUGBOARD_ExplanationBefore()
    {
        storyHelper.HelperKeySingle('A', P05ActivateKeyA);
        storyHelper.HelperKeySingle('B', P05ActivateKeyB);

        if (P05ExplanationBeforeInt >= 4 && dialogueManagerScript.clicked)
        {
            if (CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING))
            {
                enigmaMachine.EnableRotors(false, false, false, false, false, false);
                AddToQueue("P05_PLUG_ExplanationBefore5");
                nextFunction = P05_PLUG_ExplanationMiddle;
                dialogueManagerScript.clicked = false;
                dialogueManagerScript.newDialogue = true;
                SetWindowPulse(true, false, true);
                return;
            }
            else
            {
                if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
                {
                    EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
                    // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
                    enigmaMachine.EnableBlackCover(false, false, false, false);
                }
                else
                {
                    DisableRotor();
                    // enigmaMachine.EnableRotors(false, false, false, false, false, false);
                    enigmaMachine.EnableBlackCover(false, true, false, false);
                }
                SetWindowPulse(true, true, false);
            }
        }

        if (!dialogueManagerScript.clicked || P05ExplanationBeforeInt > 4) return;
        if (P05ExplanationBeforeInt == 1)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PressA");
            enigmaMachine.EnableKey(false, false, false, false);
            enigmaMachine.EnableSingleKey('A', true, true);
            P05ActivateKeyA = true;
            AddToQueue("P05_PLUG_ExplanationBefore1");
        }
        else if (P05ExplanationBeforeInt == 2)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 1) return;
            P05ActivateKeyA = false;
            P05ActivateKeyB = true;
            enigmaMachine.EnableSingleKey('B', true, true);
            AddToQueue("P05_PLUG_ExplanationBefore2");
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PressB");

        }
        else if (P05ExplanationBeforeInt == 3)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 2) return;
            P05ActivateKeyB = false;
            AddToQueue("P05_PLUG_ExplanationBefore3");
        }
        else if (P05ExplanationBeforeInt == 4)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_MoveRotorBack");
            AddToQueue("P05_PLUG_ExplanationBefore4");
            enigmaMachine.EnableSingleKey('A', false, false);
            enigmaMachine.EnableSingleKey('B', false, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING);
            // CorrectRotorPosition("III", "II", "I", 1, 1, 1);
        }
        P05ExplanationBeforeInt++;
        dialogueManagerScript.clicked = false;
        dialogueManagerScript.cutInDialogue = true;
    }

    private int P05ExplanationMiddleInt = 1;
    private void P05_PLUG_ExplanationMiddle()
    {
        if (!dialogueManagerScript.clicked) return;
        if (P05ExplanationMiddleInt == 1)
        {
            enigmaMachine.EnableWoodenBox(false, true);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraOverall.Priority)
            {
                return;
            }
            // if (!AnimationHandlerScript.Instance.ReturnPlugBoardState()) return;
            // virtualCamera.ActivateCameraOverall();
            AddToQueue("P05_PLUG_ExplanationMiddle1");
            virtualCamera.ActivateCameraOverall();
            storyHelper.HelperRotorWindow(false);
            storyHelper.HelperPlugBoardLid(true);
        }
        else if (P05ExplanationMiddleInt == 2)
        {
            if (!AnimationHandlerScript.Instance.ReturnPlugBoardState()) return;
            enigmaMachine.LowerPlugCable(true, false, false);

            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PlugAB");
            enigmaMachine.EnableBlackCover(false, false, false, false);
            enigmaMachine.EnableWoodenBox(false, false);
            virtualCamera.ActivateCameraPlugBoard();
            storyHelper.HelperPlugBoardLid(false);
            enigmaMachine.EnablePlugState(true, true, true);
            print("000 Enabling plug board cable");
            AddToQueue("P05_PLUG_ExplanationMiddle2");
        }
        else if (P05ExplanationMiddleInt == 3)
        {
            if (!PlugboardSetProperly('A', 'B')) return;
            MeldeblockUIScript.Instance.Hide();
            print("SET PLUGBOARD CORRECTLY");
            AddToQueue("P05_PLUG_ExplanationMiddle3");
            enigmaMachine.EnablePlugState(false, false, false);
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
        // pppppp
        int charInt1 = character1 - 'A';
        int charInt2 = character2 - 'A';

        Debug.Log($"charInt1: {charInt1} | PlugBoard[charInt1]: {GameManagerScript.Instance.PlugBoard[charInt1]} | " +
          $"charInt2: {charInt2} | PlugBoard[charInt2]: {GameManagerScript.Instance.PlugBoard[charInt2]} | " +
          $"Condition Result: {GameManagerScript.Instance.PlugBoard[charInt1] == charInt2 && GameManagerScript.Instance.PlugBoard[charInt2] == charInt1}");

        if (GameManagerScript.Instance.PlugBoard[charInt1] == charInt2 && GameManagerScript.Instance.PlugBoard[charInt2] == charInt1)
        {
            GameManagerScript.Instance.LockPlugBoardObjectDictionary(character1, character2, true);
            enigmaMachine.EnablePlugState(false, false, false);
            return true;
        }
        return false;
    }

    private bool IsPlugboardSetProperly(char character1, char character2)
    {
        int charInt1 = character1 - 'A';
        int charInt2 = character2 - 'A';

        return GameManagerScript.Instance.PlugBoard[charInt1] == charInt2 && 
            GameManagerScript.Instance.PlugBoard[charInt2] == charInt1;
    }

    private int P05ExplanationAfterInt = 0;
    private void P05_PLUG_ExplanationAfter()
    {
        // enigmaMachine.EnableWoodenBox(true, true);
        // TEMP adding in extra enables 
        // enigmaMachine.EnableSingleKey('A', true, true);
        enigmaMachine.EnableBlackCover(false, false, true, false);

        storyHelper.HelperKeySingle('A', P05ActivateKeyA);
        storyHelper.HelperKeySingle('B', P05ActivateKeyB);

        print($"IN AFTER STORY {P05ExplanationAfterInt}");
        
        if (!dialogueManagerScript.clicked) return;
        if (P05ExplanationAfterInt == 0)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PressA");
            enigmaMachine.EnableSingleKey('A', true, true);
            P05ExplanationAfterInt++;
            P05ActivateKeyA = true;
        }
        if (P05ExplanationAfterInt == 1)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 1) return;
            P05ActivateKeyA = false;
            P05ActivateKeyB = true;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PressB");
            AddToQueue("P05_PLUG_ExplanationAfter1");
            enigmaMachine.EnableSingleKey('B', true, true);
        }
        else if (P05ExplanationAfterInt == 2)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 2) return;
            P05ActivateKeyB = false;
            MeldeblockUIScript.Instance.Hide();
            AddToQueue("P05_PLUG_ExplanationAfter2");
        }
        else if (P05ExplanationAfterInt == 3)
        {
            AddToQueue("P05_PLUG_ExplanationAfter3");
        }
        else if (P05ExplanationAfterInt == 4)
        {
            AddToQueue("P05_PLUG_ExplanationAfter4");
            AddToQueue("P05_PLUG_ExplanationAfter5");
            AddToQueue("P06_ELECTRICITY_Opening1");
            enigmaMachine.EnableSingleKey('A', false, false);
            enigmaMachine.EnableSingleKey('B', false, false);
            nextFunction = P06_ELECTRIC_Opening;
            // TEMP Changed nextFunction to end of ELECTRIC
            // nextFunction = P06_ELECTRICITY_Closing;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            SetWindowPulse(false);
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

    public GameObject A_PlateTop;
    public GameObject A_PlateMid;
    public GameObject A_PlateBot;

    public GameObject L_PlateTop;
    public GameObject L_PlateMid;
    public GameObject L_PlateBot;

    public GameObject RightWoodenWall;
    public GameObject RightBlackWall;
    public GameObject PlugBoardWall;

    public GameObject Akey;
    private bool AkeySet = false;

    public KeySwitchOpenAnimation keySwitchAnimationA;
    public KeySwitchOpenAnimation keySwitchAnimationL;

    public PlugBoardHighlightScript plugHighlight;
    public InsulatorCableAnimator insulatorAnimator;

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
            AddToQueue("P06_ELECTRICITY_RollingRotor");
            print("Fading right walls");
            ObjectFadeManager.FadeObject(RightWoodenWall, fadeDuration, true);
            ObjectFadeManager.FadeObject(RightBlackWall, fadeDuration, true);
            ObjectFadeManager.FadeObject(LeftBlackWall, fadeDuration, true);
            KeyInputManagerScript.Instance.pauseWire = true;

            // TEMP set rotors to default position
            // rotorLPositionMOVING = 1;
            // rotorMPositionMOVING = 1;
            // rotorRPositionMOVING = 1;
        }
        else if (electricInt == 2)
        {
            // enigmaMachine.EnableBlackCover(false, true, false, false);
            enigmaMachine.EnableKey(false, false, false, true);
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraBlackCoverFlap.Priority) 
            {  
                EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
                // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
                enigmaMachine.EnableBlackCover(false, false, false, false);
            }
            else
            {
                enigmaMachine.EnableBlackCover(false, true, false, false);
                DisableRotor();
                // enigmaMachine.EnableRotors(false, false, false, false, false, false);
                SetWindowPulse(true, true, false);
            }
            // SetWindowPulse(true, true, false);
            // TEMP enable rotors to move at inital position
            // enigmaMachine.EnableRotors(true, true, true, false, false, false); 
            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore1");
            
        }
        else if (electricInt == 3)
        {
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraBlackCoverFlap.Priority) 
            {  
                enigmaMachine.EnableBlackCover(false, true, false, false);
            }
            else
            {
                enigmaMachine.EnableBlackCover(true, false, false, false);
            }
            SetWindowPulse(true, false, true);

            // enigmaMachine.EnableBlackCover(true, false, false, false);
            if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
            enigmaMachine.EnableKey(false, false, false, false);
            enigmaMachine.DisableAllInteractable();
            SetWindowPulse(false);
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore2");
            virtualCamera.ActivateCameraRightCableLight(true);
        }

        else if (electricInt == 4)
        {
            virtualCamera.ActivateCameraKeySwitchABack();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore3");
        }

        else if (electricInt == 5)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore4");
            keySwitchAnimationA.OpenKeySwitch();
        }
        else if (electricInt == 6)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore5");
            keySwitchAnimationA.ColourKeySwitchBot(true, true);
        }
        else if (electricInt == 7)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore6");
            keySwitchAnimationA.ColourKeySwitchMid(true, true);
            keySwitchAnimationA.ColourKeySwitchBot(false);
        }
        else if (electricInt == 8)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore7");
            keySwitchAnimationA.ColourKeySwitchTop(true, true);
            keySwitchAnimationA.ColourKeySwitchMid(false);
        }
        else if (electricInt == 9)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore8");
            virtualCamera.ActivateCameraKeySwitchAFront();
            keySwitchAnimationA.CloseKeySwitch();
            keySwitchAnimationA.ColourKeySwitchTop(false);
        }




        /// CHANGE HERE

        else if (electricInt == 10)
        {
            // virtualCamera.ActivateCameraKeySwitchAFront();
            keySwitchAnimationA.ColourKeySwitchTop(true, true);
            keySwitchAnimationA.ColourKeySwitchMid(true, true);
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore9");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore10");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore11");
        }
        else if (electricInt == 11)
        {
            if (!AkeySet)
            {
                enigmaMachine.EnableSingleKey('A', true, true);
                OutlineManager.PulseOutline(Akey, highlightColour);                
                AkeySet = true;
            }
            if (!KeyInputManagerScript.Instance.noKeyPressed)
            {
                keySwitchAnimationA.ColourKeySwitchTop(false);
                keySwitchAnimationA.ColourKeySwitchMid(false);
                keySwitchAnimationA.ColourKeySwitchBot(true, true);
                keySwitchAnimationA.ColourKeySwitchMid(true, true);
                enigmaMachine.EnableSingleKey('A', false, true);
                AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore12");
                AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore13");
                AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore14");
                OutlineManager.RemoveOutline(Akey);
            }
            else
            {
                return;
            }
        }
        else if (electricInt == 12)
        {
            keySwitchAnimationA.CloseKeySwitch();
            keySwitchAnimationA.ColourKeySwitchTop(false);
            keySwitchAnimationA.ColourKeySwitchMid(false);
            keySwitchAnimationA.ColourKeySwitchBot(false);
            virtualCamera.ActivateCameraPowerCableIn();
            AddToQueue("P06_ELECTRICITY_ExplanationBattery1");
        }
        else if (electricInt == 13) {
            virtualCamera.ActivateCameraPowerToSwitchRight();
            AddToQueue("P06_ELECTRICITY_ExplanationBattery2");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 4);
        }
        else if (electricInt == 14)
        {
            virtualCamera.ActivateCameraKeySwitchABack();
            keySwitchAnimationA.ColourKeySwitchBot(true, true);
            keySwitchAnimationA.ColourKeySwitchMid(true, true);
            AddToQueue("P06_ELECTRICITY_ExplanationBattery3");
            AddToQueue("P06_ELECTRICITY_ExplanationBattery4");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 0);
        }
        else if (electricInt == 15) {
            virtualCamera.ActivateCameraPowerToSwitchLeft();
            keySwitchAnimationA.ColourKeySwitchMid(false);
            keySwitchAnimationA.ColourKeySwitchBot(false);
            AddToQueue("P06_ELECTRICITY_ExplanationBattery5");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 16)
        {
            virtualCamera.ActivateCameraPowerToSwitchRight();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore1");
            OutlineManager.RemoveOutline(A_PlateTop);
            OutlineManager.RemoveOutline(A_PlateMid);
            OutlineManager.RemoveOutline(A_PlateBot);
        }


        // Add the side camera here
        else if (electricInt == 17)
        {
            virtualCamera.ActivateCameraRightCable();
            insulatorAnimator.SetInsulatorFade(InsulatorType.KeyToPlug, true);
            insulatorAnimator.SetCableElectricity(CableType.KeyToPlug, true);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore2");
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore3");
        }

// Change here

        else if (electricInt == 18)
        {
            virtualCamera.ActivateCameraSwitchToPlug();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore4");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 19)
        {
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 20)
        {
            plugHighlight.HighlightPlugA(true, true);
            virtualCamera.ActivateCameraPlugBoardA();
            virtualCamera.ActivateCameraPlugboardALight(true);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore5");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 21)
        {
            virtualCamera.ActivateCameraPlugBoard();
            virtualCamera.ActivateCameraPlugboardALight(false);
            ObjectFadeManager.FadeObject(PlugBoardWall, fadeDuration, true);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore6");
        }
        else if (electricInt == 22) {
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore7");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 23)
        {
            plugHighlight.HighlightPlugB(true, true);
            virtualCamera.ActivateCameraPlugBoardB();
            virtualCamera.ActivateCameraPlugboardBLight(true);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore8");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
            // AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore5");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }

// Change here

        else if (electricInt == 24)
        {
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
            virtualCamera.ActivateCameraPlugboardBLight(false);
            virtualCamera.ActivateCameraSwitchToPlug();
        }


        else if (electricInt == 25)
        {
            virtualCamera.ActivateCameraRightCable();
            insulatorAnimator.SetInsulatorFade(InsulatorType.PlugToRotor, true);
            insulatorAnimator.SetCableElectricity(CableType.PlugToRotor, true);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore9");
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore10");
        }

        else if (electricInt == 26)
        {
            plugHighlight.HighlightPlugA(false);
            plugHighlight.HighlightPlugB(false);
            virtualCamera.ActivateCameraInputWheel();
            insulatorAnimator.SetInsulatorFade(InsulatorType.InputWheel, true);
            insulatorAnimator.SetCableElectricity(CableType.InputWheelIn, true);
            AddToQueue("P06_ELECTRICITY_ExplanationRotor1");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor2");
        }

        else if (electricInt == 27)
        {
            virtualCamera.ActivateCameraRotorZoomIn();
            ShowRotorElectricityScript.Instance.StartWireAnimation();
            AddToQueue("P06_ELECTRICITY_ExplanationRotor3");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor4");
        }
        else if (electricInt == 28)
        {
            virtualCamera.ActivateCameraReflectorLeft();
            AddToQueue("P06_ELECTRICITY_ExplanationRotor5");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor6");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor7");
        }
        else if (electricInt == 29)
        {
            virtualCamera.ActivateCameraInputWheel();
            AddToQueue("P06_ELECTRICITY_ExplanationRotor8");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor9");
            insulatorAnimator.SetCableElectricity(CableType.InputWheelOut, true);
        }
        else if (electricInt == 30)
        {
            virtualCamera.ActivateCameraRightCable();
            insulatorAnimator.SetCableElectricity(CableType.RotorToPlug, true);
            AddToQueue("P06_ELECTRICITY_ExplanationRotor10");
            AddToQueue("P06_ELECTRICITY_ExplanationRotor11");
            ShowRotorElectricityScript.Instance.StopWireAnimation();
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 8);
        }



        // First zoom into the entry wheel
            // SHould animate the electric entering here
        // Then zoom into the rotors and make the electric animation happen here
            
        // Then zoom into the left reflector side

        // Then zoom back to the entry wheel
            // Should animate the elecitrc coming back
        // At last dialogue, camera switch back to overall cable camera

        // else if (electricInt == 18)
        // {
        //     virtualCamera.ActivateCameraRotorZoomIn();
        //     plugHighlight.HighlightPlugA(false);
        //     plugHighlight.HighlightPlugB(false);
        //     AddToQueue("P06_ELECTRICITY_ExplanationRotor1");
        //     AddToQueue("P06_ELECTRICITY_ExplanationRotor2");
        //     AddToQueue("P06_ELECTRICITY_ExplanationRotor3");
        //     AddToQueue("P06_ELECTRICITY_ExplanationRotor4");
        //     AddToQueue("P06_ELECTRICITY_ExplanationRotor5");
        //     KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 8);
        // }
        else if (electricInt == 31)
        {
            virtualCamera.ActivateCameraSwitchToPlug();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardAfter1");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 32)
        {
            plugHighlight.HighlightPlugL(true, true);
            virtualCamera.ActivateCameraPlugBoardL();
            virtualCamera.ActivateCameraPlugboardLLight(true);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardAfter2");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        
        // Switch the camera back to overall cable camera
        
        else if (electricInt == 33)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardAfter3");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }

        else if (electricInt == 34)
        {
            insulatorAnimator.SetCableElectricity(CableType.PlugToKey, true);
            virtualCamera.ActivateCameraRightCable();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardAfter4");
        }



        // Pulse the outline for top and middle plate
        else if (electricInt == 35)
        {
            virtualCamera.ActivateCameraPlugboardLLight(false);
            plugHighlight.HighlightPlugL(false);
            virtualCamera.ActivateCameraKeySwitchLBack();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter1");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);

            keySwitchAnimationL.ColourKeySwitchMid(true, true);
            keySwitchAnimationL.ColourKeySwitchMid(true, true);

            // OutlineManager.SetOutline(L_PlateTop, highlightColour);
            // OutlineManager.SetOutline(L_PlateMid, highlightColour);
            // OutlineManager.SetOutline(L_PlateBot, highlightColour);
        }
        else if (electricInt == 36)
        {
            virtualCamera.ActivateCameraKeySwitchLFront();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter2");
        }

        // A pause here so go back to back camera -> Then electricity comes out
        // Give time to process the information

        else if (electricInt == 37)
        {
            virtualCamera.ActivateCameraKeySwitchLBack();
            keySwitchAnimationL.ColourKeySwitchMid(false);
            keySwitchAnimationL.ColourKeySwitchBot(false);
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter3");
        }

// Change here
        else if (electricInt == 38)
        {
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }

        else if (electricInt == 39)
        {
            // OutlineManager.RemoveOutline(L_PlateTop);
            // OutlineManager.RemoveOutline(L_PlateMid);
            // OutlineManager.RemoveOutline(L_PlateBot);
            virtualCamera.ActivateCameraPowerToSwitchLeft();
        }

        else if (electricInt == 40)
        {
            virtualCamera.ActivateCameraBulbWireLeft();
            insulatorAnimator.SetInsulatorFade(InsulatorType.Bulb, true);
            insulatorAnimator.SetCableElectricity(CableType.Bulb, true);
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter4");
        }
        else if (electricInt == 41)
        {
            virtualCamera.ActivateCameraLBulbLow();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter5");
        }
        else if (electricInt == 42)
        {
            virtualCamera.ActivateCameraLBulbMiddle();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter6");
        }

        // Want a camera on the left hand side for bulb wire ("final destination")
            // Also run the light light bulb wire as well
        // go straight to L bulb camera bottom (And the current finds itself at the bulb)
        // go to L bulb middle camera (Follow the curernt up to the bulb)
        // go to L bulb top camera (THe bulb illuminates)

        else if (electricInt == 43)
        {
            virtualCamera.ActivateCameraLBulbTop();
            AddToQueue("P06_ELECTRICITY_ExplanationBulb1");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb2");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb3");
        }
        else if (electricInt == 44)
        {
            virtualCamera.ActivateCameraPowerCableIn();
            AddToQueue("P06_ELECTRICITY_ExplanationBulb4");
        }
        else if (electricInt == 45)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationBulb5");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb6");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 10);
        }
        else if (electricInt == 46)
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
            insulatorAnimator.DisableAllCable();
            AddToQueue("P06_ELECTRICITY_Closing1");
            nextFunction = P06_ELECTRICITY_Closing;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            KeyInputManagerScript.Instance.pauseWire = false;
            enigmaMachine.EnableSingleKey('A', false, false);
            ObjectFadeManager.FadeInObject(RightWoodenWall, fadeDuration);
            ObjectFadeManager.FadeInObject(RightBlackWall, fadeDuration);
            ObjectFadeManager.FadeInObject(LeftBlackWall, fadeDuration);
            ObjectFadeManager.FadeInObject(PlugBoardWall, fadeDuration);
            virtualCamera.ActivateCameraRightCableLight(false);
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
        if (P06ClosingIndex == 2 && !AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            AddToQueue("P06_ELECTRICITY_Closing2");
            print("STORY morse code not starting 2");
            virtualCamera.ActivateCameraOverall();
            P06ClosingIndex++;
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P06ClosingIndex == 3 && dialogueManagerScript.clicked)
        {
            SoundEffectManagerScript.Instance.PlaySoundFXClip(OpeningStaticNoise, transform, 0.6f);
            P06ClosingIndex++;
        }
        else if (P06ClosingIndex == 4 && !AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            AddToQueue("P06_ELECTRICITY_Closing3");
            AddToQueue("P06_ELECTRICITY_Closing4");
            // SoundEffectManagerScript.Instance.PlaySoundFXClip(OpeningStaticNoise, transform, 0.6f);
            SoundEffectManagerScript.Instance.PlaySoundFXClip(ContinuedStaticNoise, transform, 0.7f);
            P06ClosingIndex++;
        }
        else if (P06ClosingIndex == 5) {
            AddToQueue("P07_MORSE_Opening1");
            AddToQueue("P07_MORSE_Opening2");
            print("STORY morse code starting");
            // TEMP to skip morse code
            // morseCode.finished = false;
            nextFunction = P07_MORSE_Opening;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            // SoundEffectManagerScript.Instance.PlaySoundFXClip(ContinuedStaticNoise, transform, 0.7f);
            return;
        }
        dialogueManagerScript.clicked = false;
    }

    public AudioClip OpeningStaticNoise;
    public AudioClip ContinuedStaticNoise;
    public AudioClip SXDBKnoise;
    private bool P07morseSetUpBool = false;

    public GameObject morseCodeCanvas; 
    public MorseCodeScript morseCode = MorseCodeScript.Instance;
    private int wrongMorseIndex = 1;
    private string wrongMorseText = "P07_MORSE_WrongInput";

    private bool morseEncryptionTextSet = false;
    private String P07partialEncryptedText = "UOM YZV QJPVP GUZHQ IJWCJ ";
    private String P07morseDecoded = "";
    private String P07correctDecode = "SXDBK";
    private int P07correctIndex = 0;
    private void P07_MORSE_Opening()
    {
        print($"IN MORSE CODE {morseCode.finished}");
        if (!P07morseSetUpBool)
        {
            SoundEffectManagerScript.Instance.PlaySoundFXClip(SXDBKnoise, transform, 0.7f);
            P07morseSetUpBool = true;
        }
        if (dialogueManagerScript.clicked) 
        if (!morseEncryptionTextSet) {   
            morseCodeCanvas.SetActive(true);
            encryptionText.SetActive(true);
            TextBoxManagerScript.Instance.SetCipherText(P07partialEncryptedText + "?????");
            TextBoxManagerScript.Instance.SetPlainText("");
            TextBoxManagerScript.Instance.CentreText();
            morseEncryptionTextSet = true;
        }
        // TEMP
        if (morseCode.finished)
        {
            morseCodeCanvas.SetActive(false);
            print("STORY morse code Ending");
            morseCodeCanvas.SetActive(false);
            AddToQueue("P07_MORSE_Closing");
            encryptionText.SetActive(true);
            TextBoxManagerScript.Instance.SetCipherText(P08cipherText);
            TextBoxManagerScript.Instance.SetPlainText("");
            TextBoxManagerScript.Instance.AddColourPlainText("UOM ");
            TextBoxManagerScript.Instance.CentreText();
            TextBoxManagerScript.Instance.IncrementColourCipherText(4);
            // plainTextBox.text = "UOM ";
            // cipherTextBox.text = P08cipherText;
            nextFunction = P08_DECRYPT_Opening;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.cutInDialogue = false;
            print("STORY morse code Ending part 2");
            virtualCamera.ActivateCameraOverall();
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
        else if (morseCode.correct)
        {
            P07morseDecoded += P07correctDecode[P07correctIndex];
            P07correctIndex++;
            TextBoxManagerScript.Instance.SetCipherText(P07partialEncryptedText + P07morseDecoded + new string('?', Mathf.Max(0, 5 - P07correctIndex)));
            TextBoxManagerScript.Instance.SetPlainText("");
            TextBoxManagerScript.Instance.CentreText();
            morseCode.correct = false;
        }
    }


    private IEnumerator ExplosionSequence()
    {
        yield return new WaitForSeconds(0.2f + UnityEngine.Random.Range(0f, 0.2f));
        WarSoundScript.Instance.PlaySingleExplosionSound();

        yield return new WaitForSeconds(0.5f+ UnityEngine.Random.Range(0f, 0.1f));
        deskLamp.FlickLightSwitch();

        yield return new WaitForSeconds(0.4f + UnityEngine.Random.Range(0f, 0.2f));
        deskLamp.FlickLightSwitch();
    }


    public GameObject encryptionText;
    public TMP_Text plainTextBox;
    public TMP_Text cipherTextBox;

    public string P08cipherText = "UOM YZV QJPVP GUZHQ IJWCJ SXDBK"; 

    private bool P08loweredPlugs = false;

    private int P08DecryptOpeningInt = -1;
    private void P08_DECRYPT_Opening()
    {
        // TEMP
        // enigmaMachine.EnableWoodenBox(true, true);
        print("IN DECRYPT MESSAGE");     
        if (!dialogueManagerScript.clicked) return;   
        if (P08DecryptOpeningInt == -1)
        {
            // TEMP
            // encryptionText.SetActive(true);
            // plainTextBox.text = "UOM ";
            // cipherTextBox.text = P08cipherText;

            AddToQueue("P08_DECRYPT_Opening1");
            AddToQueue("P08_DECRYPT_Opening2");
            AddToQueue("P08_DECRYPT_Opening3");
            AddToQueue("P08_DECRYPT_Opening4");
            // MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_SetRotorUOM");
            P08DecryptOpeningInt++;
            dialogueManagerScript.cutInDialogue = true;
            // enigmaMachine.EnableBlackCover(false, true, true, false);
        }

        else if (P08DecryptOpeningInt == 0)
        {
            StartCoroutine(ExplosionSequence());
            dialogueManagerScript.clicked = false;
            P08DecryptOpeningInt++;
        }

        else if (P08DecryptOpeningInt == 1)
        {
            AddToQueue("P08_DECRYPT_Explosion1");
            AddToQueue("P08_DECRYPT_Explosion2");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
        }

// Change here


        else if (P08DecryptOpeningInt == 2)
        {
            AddToQueue("P08_DECRYPT_Opening5");
            AddToQueue("P08_DECRYPT_Opening6");
            AddToQueue("P08_DECRYPT_Opening7");
            P08DecryptOpeningInt++;
            dialogueManagerScript.cutInDialogue = true;
        }
        
        else if (P08DecryptOpeningInt == 3)
        {
            ExtraDetailScript.Instance.ForceUpdateInstruction(true);
            storyHelper.HelperInstructionBoard(true, true);
            dialogueManagerScript.clicked = false;
            P08DecryptOpeningInt++;
        }

        else if (P08DecryptOpeningInt == 4)
        {
            if (virtualCamera.cameraInstructionInteractable.Priority <= virtualCamera.cameraOverall.Priority) return;
            ExtraDetailScript.Instance.ForceUpdateInstruction(false);
            storyHelper.HelperInstructionBoard(false);
            AddToQueue("P08_DECRYPT_Opening8");
            AddToQueue("P08_DECRYPT_Opening9");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
        }

        else if (P08DecryptOpeningInt == 5)
        {
            AddToQueue("P08_DECRYPT_Opening10");
            storyHelper.HelperInstructionBoardTable(true, true);
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
        }



        else if (P08DecryptOpeningInt == 6)
        {
            virtualCamera.ActivateCameraOverall();
            storyHelper.HelperInstructionBoardTable(false);
            AddToQueue("P08_DECRYPT_Opening11");
            P08DecryptOpeningInt++;
            dialogueManagerScript.cutInDialogue = true;
        }

        else if (P08DecryptOpeningInt == 7)
        {
            SetWindowPulse(true, true, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            if (virtualCamera.cameraRotorWindow.Priority <= virtualCamera.cameraOverall.Priority) return;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_SetRotorUOM");
            AddToQueue("P08_DECRYPT_Opening12");
            P08DecryptOpeningInt++;
            dialogueManagerScript.cutInDialogue = true;
            SetWindowPulse(false);
            SetNewRotorPosition(DECRYPT_COMBINATION_THIRD, DECRYPT_COMBINATION_SECON, DECRYPT_COMBINATION_FIRST);
            enigmaMachine.EnableBlackCover(false, false, false, false);
        }
    
        else if (P08DecryptOpeningInt == 8)
        {
            // TEMP
            // aaaa
//            enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
            // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 

            // if (!CorrectRotorPosition("III", "II", "I", 21, 15, 13)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, DECRYPT_COMBINATION_THIRD, DECRYPT_COMBINATION_SECON, DECRYPT_COMBINATION_FIRST)) return;
            // enigmaMachine.EnableRotors(false, false, false, false, false, false); 
            DisableRotor();
            AddToQueue("P08_DECRYPT_SetPlugBoard1");
            AddToQueue("P08_DECRYPT_SetPlugBoard2");
            P08DecryptOpeningInt++;
            dialogueManagerScript.cutInDialogue = true;
        }




        // CHANGES HERE


        else if (P08DecryptOpeningInt == 9)
        {
            SetWindowPulse(true, false, false);
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            enigmaMachine.EnableWoodenBox(false, true);
            enigmaMachine.EnablePlugState(true, true, true);
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraOverall.Priority) return;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_PlugBoard");
            AddToQueue("P08_DECRYPT_SetPlugBoard3");
            AddToQueue("P08_DECRYPT_SetPlugBoard4");
            virtualCamera.ActivateCameraPlugBoard();
            enigmaMachine.EnableBlackCover(false, false, false, false);
            P08DecryptOpeningInt++;
            SetWindowPulse(false);
        }

        else if (P08DecryptOpeningInt == 10)
        {
            // pppppp
            if (!P08loweredPlugs && AnimationHandlerScript.Instance.ReturnPlugBoardState())
            {
                enigmaMachine.LowerPlugCable(false, true, true);
                P08loweredPlugs = true;
            }

            bool isGOSet = IsPlugboardSetProperly('G', 'O');
            bool isTWSet = IsPlugboardSetProperly('T', 'W');

            if (isGOSet)
            {
                GameManagerScript.Instance.LockPlugBoardObjectDictionary('G', 'O', true);
                enigmaMachine.EnablePlugState(true, true, true);
            }

            if (isTWSet)
            {
                GameManagerScript.Instance.LockPlugBoardObjectDictionary('T', 'W', true);
                enigmaMachine.EnablePlugState(true, true, true);    
            }

            if (isGOSet && isTWSet)
            {
                AddToQueue("P08_DECRYPT_DecipherRotorSettings1");
                AddToQueue("P08_DECRYPT_DecipherRotorSettings2");
                AddToQueue("P08_DECRYPT_DecipherRotorSettings3");
                AddToQueue("P08_DECRYPT_DecipherRotorSettings4");
                P08DecryptOpeningInt++;
                dialogueManagerScript.clicked = false;
                dialogueManagerScript.cutInDialogue = true;
                enigmaMachine.EnablePlugState(false, false, false);    
                enigmaMachine.EnableKey(false, false, false, false);
            }
        }

        else if (P08DecryptOpeningInt == 11)
        {
            virtualCamera.ActivateCameraKeyBoard();
            AddToQueue("P08_DECRYPT_DecipherRotorSettings5");
            AddToQueue("P08_DECRYPT_DecipherRotorSettings6");
            P08DecryptOpeningInt++;
            dialogueManagerScript.cutInDialogue = true;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_TypeLetterYZV");
        }
        else if (P08DecryptOpeningInt == 12)
        {
            storyHelper.HelperKeySingle('Y', true, true);
            P08DecryptOpeningInt++;
        }
        
        else if (P08DecryptOpeningInt == 13)
        {
            enigmaMachine.EnableSingleKey('Y', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                AddToPlainText('M', false);
                storyHelper.HelperKeySingle('Y', false);
            }
        }
        else if (P08DecryptOpeningInt == 14)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('Y', false, false);
                P08DecryptOpeningInt++;
            }
        }

        else if (P08DecryptOpeningInt == 15)
        {
            AddToQueue("P08_DECRYPT_DecipherRotorSettings7");
            AddToQueue("P08_DECRYPT_DecipherRotorSettings8");
            P08DecryptOpeningInt++;
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P08DecryptOpeningInt == 16)
        {
            storyHelper.HelperKeySingle('Z', true, true);
            P08DecryptOpeningInt++;
        }
        else if (P08DecryptOpeningInt == 17)
        {
            enigmaMachine.EnableSingleKey('Z', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                AddToPlainText('A', false);
                storyHelper.HelperKeySingle('Z', false);
            }
        }
        else if (P08DecryptOpeningInt == 18)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('Z', false, false);
                P08DecryptOpeningInt++;
                storyHelper.HelperKeySingle('V', true, true);
            }
        }
        else if (P08DecryptOpeningInt == 19)
        {
            enigmaMachine.EnableSingleKey('V', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                AddToPlainText('N', false);
                storyHelper.HelperKeySingle('V', false);
            }
        }
        else if (P08DecryptOpeningInt == 20)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('V', false, false);
                P08DecryptOpeningInt++;
            }
        }

        else if (P08DecryptOpeningInt == 21)
        {
            AddToQueue("P08_DECRYPT_DecipherRotorSettings9");
            AddToQueue("P08_DECRYPT_DecipherRotorSettings10");
            AddToQueue("P08_DECRYPT_DecipherRotorSettings11");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
        }

        else if (P08DecryptOpeningInt == 22)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_SetRotorMAN");
            // AddToQueue("P08_DECRYPT_DecipherRotorSettings4");
            P08DecryptOpeningInt++;
            // dialogueManagerScript.cutInDialogue = true;
            enigmaMachine.EnableBlackCover(false, true, false, false);
        }

        else if (P08DecryptOpeningInt == 23)
        {
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraOverall.Priority) 
            {
                EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
                // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
                SetWindowPulse(false);
                enigmaMachine.EnableBlackCover(false, false, false, false);
            }
            else
            {
                DisableRotor();
                // enigmaMachine.EnableRotors(false, false, false, false, false, false);
                SetWindowPulse(true, true, false);
            }

            // if (!CorrectRotorPosition("III", "II", "I", 13, 1, 14)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, DECRYPT_COMBINATION_THIRD_TRUE, DECRYPT_COMBINATION_SECON_TRUE, DECRYPT_COMBINATION_FIRST_TRUE)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            enigmaMachine.EnableBlackCover(false, false, false, false);
            rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
            rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
            rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
            P08DecryptOpeningInt++;
            SetWindowPulse(false);
        }
        else if (P08DecryptOpeningInt == 24)
        {
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting1");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting2");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting3");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting4");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting5");
            AddToQueue("P08_DECRYPT_ExplanationRotorSetting6");
            AddToQueue("P08_DECRYPT_DecryptText1");
            dialogueManagerScript.cutInDialogue = true;
            P08DecryptOpeningInt++;
        }
        else if (P08DecryptOpeningInt == 25)
        {
            enigmaMachine.EnableBlackCover(false, true, false, false);
            storyHelper.HelperRotorWindow(true, true);
            P08DecryptOpeningInt++;
        }
        else if (P08DecryptOpeningInt == 26)
        { 
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority) return;
            AddToQueue("P08_DECRYPT_DecryptText2");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.cutInDialogue = false;
            P08currentCipherLetter = P08ShortenedCipherText[P08cipherTextIndex];
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_TypeMessage");
            nextFunction = P08_DECRYPT_DecryptText;
            enigmaMachine.EnableBlackCover(false, false, false, false);
            storyHelper.HelperRotorWindow(false);
            return;
        }
    }

    // TEMP shortened down message
    public string P08ShortenedCipherText = "QJPVPGUZHQIJWCJSXDBK";  
    // public string P08ShortenedCipherText = "QJP";  

    private int P08cipherTextIndex = 0;
    private bool P08keyHeldDown = false;
    private bool P08correct = false;
    private bool P08wrongKeyPress = false;
    private char P08currentCipherLetter = 'Q';
    private char P08comparisonChar = ' ';
    private bool  P08finished = false;

    private string P08wrongLetterSentence = "P08_DECRYPT_WrongTypingMistake";
    private int P08wrongLetterSentenceCounter = 1;
    private string FinishedMessage = "UOM MAN ALLIES NEARING BASE";

    private bool P08decryptSetUp = false;
    private bool P08stillOnRotorWindow = false;
    private bool P08wrongDialogue = false;


/// <summary MODEL>

    private void P08_DECRYPT_DecryptText()
    {
        if (!P08decryptSetUp)
        {
            storyHelper.HelperPowerLever(false);
            storyHelper.HelperRotorWindow(false);
            storyHelper.HelperReflectorHolder(false);
            storyHelper.HelperBlackFlap(false);
            enigmaMachine.EnableKey(true, true, true, false);
            P08decryptSetUp = true;
        }

        if (P08stillOnRotorWindow)
        {
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
            {
                SetWindowPulse(true);
                enigmaMachine.EnableBlackCover(false, true, false, false);
            }
            else
            {
                P08stillOnRotorWindow = false;
                SetWindowPulse(false);
                enigmaMachine.EnableBlackCover(false, false, false, false);
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_TypeMessage");
            }
            return;
        }

        if (KeyInputManagerScript.Instance.noKeyPressed)
        {
            if (P08wrongKeyPress)
            {
                if (!P08wrongDialogue)
                {
                    P08wrongLetterDialogue();
                    // MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_WrongLetter");
                    P08wrongDialogue = true;
                }
                P08wrongKeyPress = WrongInput(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING);
                if (!P08wrongKeyPress)
                {
                    P08stillOnRotorWindow = true;
                    P08wrongDialogue = false;
                }
            }
            else if (P08correct)
            {
                // print($"Adding character: {P08ShortenedCipherText[P08cipherTextIndex]}");
                // AddToPlainText(P08ShortenedCipherText[P08cipherTextIndex]);
                P08cipherTextIndex++;
                SetNewRotorPosition();
                P08correct = false;
                if (P08cipherTextIndex >= P08ShortenedCipherText.Length)
                {
                    P08finished = true;
                    TextBoxManagerScript.Instance.SetPlainText("");
                    TextBoxManagerScript.Instance.AddColourPlainText(FinishedMessage);
                    return;
                }
                else if (P08cipherTextIndex == 7)
                {
                    currentFunction = P08_DECRYPT_AlliesMessage;
                    P08_DECRYPT_AlliesMessage();
                }
                else if (P08cipherTextIndex == 15)
                {
                    currentFunction = P08_DECRYPT_NearingMessage;
                    P08_DECRYPT_NearingMessage();
                }
            }
        }

        if (P08cipherTextIndex >= P08ShortenedCipherText.Length)
        {
            // finish ehre
            AddToQueue("P08_DECRYPT_Closing1");
            nextFunction = P08_DECRYPT_Closing;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            MeldeblockUIScript.Instance.Hide();
            return;
        }

        if (P08correct || P08wrongKeyPress) return;
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 0)
        {
            char character;
            foreach(Char characterInt in KeyInputManagerScript.Instance.keyHeldDownList)
            {
                character = (char)(characterInt + 'A');
                if (character == P08ShortenedCipherText[P08cipherTextIndex])
                {
                    P08correct = true;
                    AddToPlainText(P08ShortenedCipherText[P08cipherTextIndex], true, true);
                    return;
                }
            }
            P08wrongKeyPress = true;
        }
    }

    private void P08wrongLetterDialogue()
    {
        AddToQueue(P08wrongLetterSentence + P08wrongLetterSentenceCounter);
        P08wrongLetterSentenceCounter++;
        if (P08wrongLetterSentenceCounter >= 10)
        {
            P08wrongLetterSentenceCounter = 0;
        }
        dialogueManagerScript.cutInDialogue = true;
        // MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_WrongLetter");
    }

/// 
/// 
/// 
/// 
/// </summary>

    private int P08alliesMessageInt = 1;
    private void P08_DECRYPT_AlliesMessage()
    {
        enigmaMachine.EnableKey(false, false, false, false);
        if (!dialogueManagerScript.clicked) return;
        if (P08alliesMessageInt == 1)
        {
            // WarSoundScript.Instance.PlaySingleExplosionSound(0.2f);
            AddToQueue("P08_DECRYPT_Allies1");
        }
        else if (P08alliesMessageInt == 2)
        {
            AddToQueue("P08_DECRYPT_Allies2");
        }
        else if (P08alliesMessageInt == 3)
        {
            AddToQueue("P08_DECRYPT_Allies3");
            nextFunction = P08_DECRYPT_DecryptText;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            P08decryptSetUp = false;
            return;
        }
        dialogueManagerScript.clicked = false;
        dialogueManagerScript.cutInDialogue = true;
        P08alliesMessageInt++;
    }

    private int P08nearingMessageInt = 1;
    private void P08_DECRYPT_NearingMessage()
    {
        enigmaMachine.EnableKey(false, false, false, false);
        if (!dialogueManagerScript.clicked) return;
        if (P08nearingMessageInt == 1)
        {
            AddToQueue("P08_DECRYPT_Nearing1");
        }
        else if (P08nearingMessageInt == 2)
        {
            AddToQueue("P08_DECRYPT_Nearing2");
            StartCoroutine(ExplosionSequence());
            nextFunction = P08_DECRYPT_DecryptText;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            P08decryptSetUp = false;
            return;
        }
        dialogueManagerScript.clicked = false;
        dialogueManagerScript.cutInDialogue = true;
        P08nearingMessageInt++;

    }
 
    private void AddToPlainText(Char newCipherChar, bool decode=true, bool addSpacing=true)
    {
        if ((TextBoxManagerScript.Instance.plainText.Length - 7) % 6 == 0 && addSpacing)
        {
            // plainTextBox.text += " ";
            TextBoxManagerScript.Instance.AddColourPlainText(" ");
            TextBoxManagerScript.Instance.IncrementColourCipherText(1);
        }
        // plainTextBox.text += (char)(GameManagerScript.Instance.FindEncryptedText(newCipherChar.ToString()) + 'A');
        if (decode) TextBoxManagerScript.Instance.AddColourPlainText(((char)(GameManagerScript.Instance.FindEncryptedText(newCipherChar.ToString()) + 'A')).ToString());
        else TextBoxManagerScript.Instance.AddColourPlainText(newCipherChar.ToString());
        TextBoxManagerScript.Instance.IncrementColourCipherText(1);
    }

    private void AddToCipherText(Char newPlainChar, bool decode=true, bool addSpacing=true)
    {
        if ((TextBoxManagerScript.Instance.cipherText.Length - 7) % 6 == 0  && addSpacing)
        {
            cipherTextBox.text += " ";
            TextBoxManagerScript.Instance.AddColourCipherText(" ");
            TextBoxManagerScript.Instance.IncrementColourPlainText(1);
        }
        // cipherTextBox.text += (char)(GameManagerScript.Instance.FindEncryptedText(newPlainChar.ToString()) + 'A');
        if (decode) TextBoxManagerScript.Instance.AddColourCipherText(((char)(GameManagerScript.Instance.FindEncryptedText(newPlainChar.ToString()) + 'A')).ToString());
        else TextBoxManagerScript.Instance.AddColourPlainText(newPlainChar.ToString());
        TextBoxManagerScript.Instance.IncrementColourPlainText(1);
    }

    // private bool P08_DECRYPT_closingFlag = false; 
    private int P08closingIndex = 1;
    private void P08_DECRYPT_Closing()
    {
        print("IN P08_DECRYPT_Closing");
        // if (!P08_DECRYPT_closingFlag)
        // {
        //     AddToQueue("P08_DECRYPT_Closing2");
        //     AddToQueue("P08_DECRYPT_Closing3");
        //     P08_DECRYPT_closingFlag = true;
        //     dialogueManagerScript.cutInDialogue = true;
        //     dialogueManagerScript.clicked = false;
        // }
        if (!dialogueManagerScript.clicked) return;
        if (P08closingIndex == 1)
        {
            WarSoundScript.Instance.PlayInitialExplosionSound();            
        }
        else if (P08closingIndex == 2)
        {
            AddToQueue("P08_DECRYPT_Closing2");
        }
        else if (P08closingIndex == 3)
        {
            AddToQueue("P08_DECRYPT_Closing3");        
            WarSoundScript.Instance.PlaySirenSound();
            WarSoundScript.Instance.PlayRepeatedExplosionSound();
        }
        else if (P08closingIndex == 4)
        {
            AddToQueue("P08_DECRYPT_Closing4");    
            WarSoundScript.Instance.PlayScreamSound1(); 
            WarSoundScript.Instance.PlayFootStep();   
        }

        else if (P08closingIndex == 5)
        {
            AddToQueue("P08_DECRYPT_Closing5");
            AddToQueue("P08_DECRYPT_Closing6");
            WarSoundScript.Instance.PlayContinuedExplosionSound();
            print("IN P08_DECRYPT_CLOSING IF STATEMENT [][]");
            nextFunction = P09_BROKEN_SettingRotor;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            TextBoxManagerScript.Instance.HideText();
            return;
        }
        else
        {
            return;
        }
        print("IN P08_DECRYPT_CLOSING [][]");
        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        P08closingIndex++;
    }


    private int P09_BROKEN_SettingRotorInt = -1;
    private bool P09keyAlreadyPressed = false;
    [SerializeField] private ChoosingMessageScript chooseMessage;
    private void P09_BROKEN_SettingRotor()
    {

        // TEMP for allowing box to open and close

        print($"IN P09_BROKEN_SettingRotor [][] {P09_BROKEN_SettingRotorInt} ");

        if (!dialogueManagerScript.clicked) return;

        print($"IN P09_BROKEN_SettingRotor CLICKED [][] {P09_BROKEN_SettingRotorInt}");

        if (P09_BROKEN_SettingRotorInt == -1)
        {
            WarSoundScript.Instance.PlayWoodFootStep();
            StartCoroutine(ExplosionSequence());
            AddToQueue("P09_BROKEN_PreambleSelection1");
            AddToQueue("P09_BROKEN_PreambleSelection2");
            AddToQueue("P09_BROKEN_PreambleSelection3");
            dialogueManagerScript.cutInDialogue = true;
        }


        else if (P09_BROKEN_SettingRotorInt == 0)
        {
            WarSoundScript.Instance.PlayScreamSound2();
            print($"IN P09_BROKEN_SettingRotor CLICKED at 0 [][] {P09_BROKEN_SettingRotorInt}");
            AddToQueue("P09_BROKEN_RotorSetting1");
            rotorLPositionMOVING = ENCRYPT_COMBINATION_THIRD_TOO;
            rotorMPositionMOVING = ENCRYPT_COMBINATION_SECON_TOO;
            rotorRPositionMOVING = ENCRYPT_COMBINATION_FIRST_TOO;
            dialogueManagerScript.cutInDialogue = true;
            // TEMP true for battery
            // enigmaMachine.EnableBlackCover(false, true, true, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            enigmaMachine.EnableWoodenBox(true, false);
            enigmaMachine.EnableKey(false, false, false, false);
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_SetRotorTOO");
            TextBoxManagerScript.Instance.SetPlainText("TOO TIL");
            TextBoxManagerScript.Instance.SetCipherText("");
            TextBoxManagerScript.Instance.AddColourCipherText("TOO ");
            TextBoxManagerScript.Instance.IncrementColourPlainText(4);
        }

        else if (P09_BROKEN_SettingRotorInt == 1)
        {
            SetWindowPulse(true, true, false);
            if (virtualCamera.cameraRotorWindow.Priority <= virtualCamera.cameraOverall.Priority) return;
            StartCoroutine(ExplosionSequence());
            WarSoundScript.Instance.PlayClothFootStep();
            enigmaMachine.EnableBlackCover(false, false, false, false);
            SetWindowPulse(false);
        }

        else if (P09_BROKEN_SettingRotorInt == 2)
        {
            // TEMP for making 123 rotors interactable
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority) EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
            else  DisableRotor();

            // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 

            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            DisableRotor();
            StartCoroutine(ExplosionSequence());
            enigmaMachine.EnableBlackCover(false, true, false, false);
            AddToQueue("P09_BROKEN_RotorSetting2");
            enigmaMachine.EnableSingleKey('T', true, false);
            dialogueManagerScript.cutInDialogue = true;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_TypeLetterTIL");
            storyHelper.HelperKeySingle('T', true, true);
            P09_BROKEN_SettingRotorInt++;
            return;
        }
        // IF for pressing T
        else if (P09_BROKEN_SettingRotorInt == 3)
        {
            SetWindowPulse(true, false, true);
            if (KeyInputManagerScript.Instance.noKeyPressed) return;
            P09keyAlreadyPressed = true;
            AddToCipherText('T');
            storyHelper.HelperKeySingle('T', false);
            P09_BROKEN_SettingRotorInt++;
            return;
        }
        // If for pressing I
        else if (P09_BROKEN_SettingRotorInt == 4)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) 
            {
                enigmaMachine.EnableSingleKey('T', false, false);
                enigmaMachine.EnableSingleKey('I', true, false);
                storyHelper.HelperKeySingle('I', true, true);
                P09keyAlreadyPressed = false;
                print("IN NO PRESS I");
                return;
            }
            if (P09keyAlreadyPressed) return;
            StartCoroutine(ExplosionSequence());
            P09keyAlreadyPressed = true;
            AddToCipherText('I');
            print("IN After PRESS I");
            storyHelper.HelperKeySingle('I', false);
            P09_BROKEN_SettingRotorInt++;
            return;
        }
        // If for pressing L
        else if (P09_BROKEN_SettingRotorInt == 5)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) 
            {
                enigmaMachine.EnableSingleKey('I', false, false);
                enigmaMachine.EnableSingleKey('L', true, false);
                storyHelper.HelperKeySingle('L', true, true);
                P09keyAlreadyPressed = false;
                print("IN NO PRESS L");
                return;
            }
            if (P09keyAlreadyPressed) return;
            storyHelper.HelperKeySingle('L', false);
            print("IN AFTER PRESS L");
            AddToQueue("P09_BROKEN_RotorSetting3");
            dialogueManagerScript.cutInDialogue = true;
            AddToCipherText('L');
            rotorLPositionMOVING = ENCRYPT_COMBINATION_THIRD_TIL;
            rotorMPositionMOVING = ENCRYPT_COMBINATION_SECON_TIL;
            rotorRPositionMOVING = ENCRYPT_COMBINATION_FIRST_TIL;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_SetRotorTIL");
            P09_BROKEN_SettingRotorInt++;
            return;
        }
        else if (P09_BROKEN_SettingRotorInt == 6)
        {
            // TEMP changing rotor enables
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            SetWindowPulse(true, true, false);
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority) EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
            else  DisableRotor();
            // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            DisableRotor();
            AddToQueue("P09_BROKEN_MessageBefore1");
            AddToQueue("P09_BROKEN_MessageBefore2");
            AddToQueue("P09_BROKEN_MessageBefore3");
            StartCoroutine(ExplosionSequence());

            // enigmaMachine.EnableSingleKey('T', true, false);
            // dialogueManagerScript.cutInDialogue = true;
            // enigmaMachine.EnableKey(true, true, true, false);
            // MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_EncryptMessage");
            // // TextBoxManagerScript.Instance.SetPlainText("TOO TIL THIRD XPLAT OONXR ETREA TINGX");
            // TextBoxManagerScript.Instance.SetPlainText("TOO TIL 3RD Platoon Retreating.");
            // TextBoxManagerScript.Instance.IncrementColourPlainText(7);
            // // TextBoxManagerScript.Instance.AddColourCipherText("TOO ");
        }

        // Put minigame here

        else if (P09_BROKEN_SettingRotorInt == 7)
        {

            AddToQueue("P09_BROKEN_MessageBefore4");
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_ChooseMessage");
            enigmaMachine.DisableAllInteractable();
            dialogueManagerScript.cutInDialogue = true;
            chooseMessage.gameObject.SetActive(true);
            virtualCamera.ActivateCameraOverall();
        } 

        else if (P09_BROKEN_SettingRotorInt == 8)
        {
            if (chooseMessage.decisionMade == 0) return;
            AddToQueue("P09_BROKEN_MessageAfter0");
            AddToQueue("P09_BROKEN_MessageAfter1");
            AddToQueue("P09_BROKEN_MessageDecisionMessage" + chooseMessage.decisionMade);
            AddToQueue("P09_BROKEN_MessageDecisionOutcome" + chooseMessage.decisionMade);
            dialogueManagerScript.cutInDialogue = true;
            chooseMessage.CloseEverything();
            chooseMessage.gameObject.SetActive(false);
            StartCoroutine(ExplosionSequence());
        }
        else if (P09_BROKEN_SettingRotorInt == 9)
        {
            virtualCamera.ActivateCameraKeyBoard();
            AddToQueue("P09_BROKEN_MessageAfter2");
            AddToQueue("P09_BROKEN_MessageAfter3");
            dialogueManagerScript.cutInDialogue = true;
            StartCoroutine(ExplosionSequence());
        }
        else if (P09_BROKEN_SettingRotorInt == 10)
        {
            AddToQueue("P09_BROKEN_MessageAfter4");
            AddToQueue("P09_BROKEN_MessageAfter5");
            dialogueManagerScript.cutInDialogue = true;
            StartCoroutine(ExplosionSequence());
        }        
        else if (P09_BROKEN_SettingRotorInt == 11)
        {
            AddToQueue("P09_BROKEN_MessageAfter6");
            dialogueManagerScript.cutInDialogue = true;
            StartCoroutine(ExplosionSequence());
        }


        // else if (P09_BROKEN_SettingRotorInt == 7)
        // {
        //     SetWindowPulse(true, false, true);
        //     if(KeyInputManagerScript.Instance.noKeyPressed) return;
        //     enigmaMachine.EnableKey(false, false, false, false);
        //     AddToQueue("P09_BROKEN_Misspelling1");
        //     AddToQueue("P09_BROKEN_Misspelling2");
        //     AddToQueue("P09_BROKEN_Misspelling3");
        //     dialogueManagerScript.cutInDialogue = true;
        // }
        // else if (P09_BROKEN_SettingRotorInt == 8)
        // {
        //     MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P10_ENCRYPT_BODY_RollRotorBack");
        //     print("#'#'#'#");
        //     P09_BROKEN_SettingRotorInt++;
        //     return;
        // }
        // else if (P09_BROKEN_SettingRotorInt == 9)
        // {
        //     // Change cipher and plain text box here

        //     // TEMP change rotor enables
        //     // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
        //     TextBoxManagerScript.Instance.SetPlainText("TOO TIL THIRD XPLAT OONXR ETREA TINGX");
        //     TextBoxManagerScript.Instance.IncrementColourPlainText(7);
        //     SetWindowPulse(true, true, false);
        //     if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority) 
        //     {
        //         EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
        //         enigmaMachine.EnableBlackCover(false, false, false, false);
        //     }
        //     else  DisableRotor();
        //     // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
        //     // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
        //     if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
        //     // enigmaMachine.EnableRotors(false, false, false, false, false, false);
        //     DisableRotor();
        //     AddToQueue("P09_BROKEN_Misspelling4");
        //     SetWindowPulse(true, false, true);
        //     enigmaMachine.EnableBlackCover(false, true, false, false);
        //     dialogueManagerScript.cutInDialogue = true;
        //     P09_BROKEN_SettingRotorInt++;
        //     return;
        // }
        else if (P09_BROKEN_SettingRotorInt == 12)
        {
            nextFunction = P09_BROKEN_FixLightBulb;
            AddToQueue("P09_BROKEN_MessageAfter7");
            TextBoxManagerScript.Instance.SetPlainText("TOO TIL THIRD XPLAT OONXR ETREA TINGX");
            TextBoxManagerScript.Instance.IncrementColourPlainText(7);
            dialogueManagerScript.newDialogue = true;
            SetWindowPulse(false);
        }
        else
        {
            return;
        }
        dialogueManagerScript.clicked = false;
        P09_BROKEN_SettingRotorInt++;
    }


    private int P09_BROKEN_FixLightBulbInt = 1;
    private bool P09properMethod = false;
    private bool lampboardPulsingSet = false;
    public GameObject lampboard;
    public GameObject P09bulbsTop;
    public GameObject P09bulbsMid;
    public GameObject P09bulbsBot;
    public GameObject lampTestingHole;
    public GameObject bin;
    public GameObject spareBulb;
    private bool P09rotorCorrect = false;
    private bool P09rotorCorrectForHold = false;
    private char P09heldDownKey = 'a';

    
    private void P09enableKeyboard()
    {
        P09rotorCorrect = CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, ENCRYPT_COMBINATION_THIRD_TIL, ENCRYPT_COMBINATION_SECON_TIL, ENCRYPT_COMBINATION_FIRST_TIL);
        
        RotorMasterScript rotor1 = GameManagerScript.Instance.ReturnRotor(1);
        int rotor1Position = rotor1.GetComponent<RotorScript>().rotorValue;


        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 0 && rotor1Position == (ENCRYPT_COMBINATION_FIRST_TIL+1) && P09heldDownKey == 'a')
        {
            P09heldDownKey = (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A');
        }

        Debug.Log(
            $"[P09090909 Debug] " +
            $"rotor1Position={rotor1Position} ((ENCRYPT_COMBINATION_FIRST_TIL+1)={(ENCRYPT_COMBINATION_FIRST_TIL+1)}) | " +
            $"P09rotorCorrect={P09rotorCorrect} | " +
            $"heldCount={KeyInputManagerScript.Instance.keyHeldDownList.Count} | " +
            $"P09heldDownKey='{P09heldDownKey}'"
        );

        print($"0909090 IN ENABLE KEYBOARD {P09rotorCorrect} ___ {P09heldDownKey} __ ");
        if (P09heldDownKey != 'a')
        {
            print("0909090 in first");
            enigmaMachine.EnableKey(true, true, true, true);
            enigmaMachine.EnableSingleKey(P09heldDownKey, false, true);
        }
        else if (P09rotorCorrect && P09heldDownKey == 'a')
        {
            print("0909090 in second");
            enigmaMachine.EnableKey(true, true, true, true);
            enigmaMachine.UpdateAllKeysHoldDown(true, true);
        }
        else
        {
            print("0909090 in third");
            enigmaMachine.UpdateAllKeysHoldDown(false, false);
            enigmaMachine.EnableKey(true, true, true, true);
        }
    }

    
    private void P09_BROKEN_FixLightBulb()
    {

        if (P09_BROKEN_FixLightBulbInt == 1)
        {
            // TEMP battery make true and make wooden box moveable
            enigmaMachine.EnableBlackCover(false, true, false, false);
            // enigmaMachine.EnableKey(true, true, true, true);
            enigmaMachine.UpdateAllKeysHoldDown(true);
            KeyInputManagerScript.Instance.breakNextBulb = true;
            P09_BROKEN_FixLightBulbInt++;
            print($"#### P09 fix light bulb {P09_BROKEN_FixLightBulbInt} __ {dialogueManagerScript.clicked} __ ");
            return;
        }

        if (!dialogueManagerScript.clicked) {
            print($"##### P09 fix light bulb {P09_BROKEN_FixLightBulbInt} __ {dialogueManagerScript.clicked} __ ");
            return;
        }

        else if (P09_BROKEN_FixLightBulbInt == 2)
        {
            print($"##### P09 fix light bulb {P09_BROKEN_FixLightBulbInt} __ {dialogueManagerScript.clicked} __ ");
            SetWindowPulse(true, false, true);
            if (KeyInputManagerScript.Instance.noKeyPressed) return;
            AddToQueue("P09_BROKEN_BrokenBulb1");
            AddToQueue("P09_BROKEN_BrokenBulb2");
            AddToQueue("P09_BROKEN_BrokenBulb3");
            AddToQueue("P09_BROKEN_BrokenBulb4");
            enigmaMachine.UpdateAllKeysHoldDown(false, true);
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P09_BROKEN_FixLightBulbInt == 3)
        {
            enigmaMachine.EnableBlackCover(true, false, false, false);
            enigmaMachine.EnableKey(false, false, false, false);
            if (!lampboardPulsingSet)
            {
                storyHelper.HelperBlackFlap(true, true);
                // OutlineManager.PulseOutline(lampboard, highlightColour);
                lampboardPulsingSet = true;
            }
            if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
            // OutlineManager.RemoveOutline(lampboard);
            storyHelper.HelperBlackFlap(false);
            OutlineManager.PulseOutline(P09bulbsTop, highlightColour);
            OutlineManager.PulseOutline(P09bulbsMid, highlightColour);
            OutlineManager.PulseOutline(P09bulbsBot, highlightColour);
            AddToQueue("P09_BROKEN_BrokenBulb5");
            dialogueManagerScript.cutInDialogue = true;

            // OutlineManager.PulseOutline(lampTestingHole, highlightColour);
        }

        else if (P09_BROKEN_FixLightBulbInt == 4)
        {
            AddToQueue("P09_BROKEN_BrokenBulb6");
            AddToQueue("P09_BROKEN_BrokenBulb7");
            virtualCamera.ActivateCameraBulbTesting();
            dialogueManagerScript.cutInDialogue = true;
            OutlineManager.RemoveOutline(P09bulbsTop);
            OutlineManager.RemoveOutline(P09bulbsMid);
            OutlineManager.RemoveOutline(P09bulbsBot);
            OutlineManager.PulseOutline(lampTestingHole, highlightColour);
        }
        else if (P09_BROKEN_FixLightBulbInt == 5)
        {
            AddToQueue("P09_BROKEN_BrokenBulb7");
            dialogueManagerScript.cutInDialogue = true;
        }

        else if (P09_BROKEN_FixLightBulbInt == 6)
        {
            AddToQueue("P09_BROKEN_BrokenBulb8");
            virtualCamera.ActivateCameraBin();        
            OutlineManager.RemoveOutline(lampTestingHole);
            OutlineManager.PulseOutline(bin, highlightColour);
            dialogueManagerScript.cutInDialogue = true;
        }



        // CHange here


        else if (P09_BROKEN_FixLightBulbInt == 7) {
            OutlineManager.RemoveOutline(bin);
            OutlineManager.PulseOutline(spareBulb, highlightColour);
            AddToQueue("P09_BROKEN_BrokenBulb9");
            virtualCamera.ActivateCameraSpareBulb();
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P09_BROKEN_FixLightBulbInt == 8) {
            virtualCamera.ActivateCameraLampBoard();
            AddToQueue("P09_BROKEN_BrokenBulb10");
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P09_BROKEN_FixLightBulbInt == 9) {
            AddToQueue("P09_BROKEN_BrokenBulb11");
            OutlineManager.RemoveOutline(spareBulb);
            enigmaMachine.EnableBlackCover(true, true, false, false);
            enigmaMachine.EnableKey(false, false, false, false);
            enigmaMachine.EnableBulb(true, true, true, false);
            enigmaMachine.EnableSpareBulb(true);
            enigmaMachine.EnableBin(true);
            dialogueManagerScript.cutInDialogue = true;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_ReplaceBulb");
        }
        else if (P09_BROKEN_FixLightBulbInt == 10)
        {

            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraOverall.Priority) {
                enigmaMachine.EnableBlackCover(false, true, false, false);
                EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
                // aaaaa
            }
            else 
            {
                enigmaMachine.EnableBlackCover(true, true, false, false);
                DisableRotor();
            }

            if (virtualCamera.cameraLampBoard.Priority <= virtualCamera.cameraOverall.Priority) enigmaMachine.EnableBulb(true, true, true, true);
            else enigmaMachine.EnableBulb(true, true, true, false);
            P09enableKeyboard();            

            // if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority) EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
            // else  DisableRotor();
            // // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            // if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            // enigmaMachine.EnableRotors(false, false, false, false, false, false);
            // DisableRotor();






            P09properMethod = P09properMethod || KeyInputManagerScript.Instance.keyHeldDownList.Count >= 2;
            if (dialogueManagerScript.clicked) dialogueTextScript.HideDialogueBox();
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
            enigmaMachine.UpdateAllKeysHoldDown(false, false);
            LampTestingScript.Instance.numberOfTries = 0;
            nextFunction = P10_ENCRYPT_EncryptingWordSetUp;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;

        }
        else
        {
            print($"##### P09 fix light bulb {P09_BROKEN_FixLightBulbInt} __ {dialogueManagerScript.clicked} __ ");
            return;
        }
        print($"####### P09 fix light bulb {P09_BROKEN_FixLightBulbInt} __ {dialogueManagerScript.clicked} __ ");
        P09_BROKEN_FixLightBulbInt++;
        dialogueManagerScript.clicked = false;
    }

    private bool P10KeyPress = false;
    private bool P10WrongKeyPress = false;
    private string P10wrongKey = "P10_ENCRYPT_WrongKey";
    private int P10wrongKeyInt = 1;
    private string P10fixRotor = "P10_ENCRYPT_FixRotor";
    private int P10fixRotorInt = 1;


    private int P10bulbBreakingInt = 1;
    private bool P10finishedFixingBulb = false;
    private bool P10wordSetupDialogue = false;


    private void P10_ENCRYPT_EncryptingWordSetUp()
    {
        // TEMP to skip bulb everything else:
        // TextBoxManagerScript.Instance.SetPlainText("TOO TIL");
        // TextBoxManagerScript.Instance.SetCipherText("");
        // TextBoxManagerScript.Instance.AddColourCipherText("TOO ");
        // TextBoxManagerScript.Instance.IncrementColourPlainText(4);
        // TextBoxManagerScript.Instance.SetPlainText("TOO TIL THIRD XPLAT OONXR ETREA TINGX");
        // TextBoxManagerScript.Instance.IncrementColourPlainText(7);
        // rotorLPositionMOVING = ENCRYPT_COMBINATION_THIRD_TIL;
        // rotorMPositionMOVING = ENCRYPT_COMBINATION_SECON_TIL;
        // rotorRPositionMOVING = ENCRYPT_COMBINATION_FIRST_TIL;


        // TextBoxManagerScript.Instance.SetPlainText("TOO TIL THIRD XPLAT OONXR ETREA TINGX");
        // TextBoxManagerScript.Instance.AddColourCipherText("TOO ");
        // plainTextBox.text = "TOO TIL THIRD XPLAT OONXR ETREA TINGX";
        // cipherTextBox.text = "TOO XXX "; 
        if (!dialogueManagerScript.clicked) return;
        if (!P10wordSetupDialogue)
        {
            AddToQueue("P10_ENCRYPT_Encrypting1");
            AddToQueue("P10_ENCRYPT_Encrypting2");
            dialogueManagerScript.cutInDialogue = true;
            P10wordSetupDialogue = true;
            storyHelper.HelperBlackFlap(true);
        }
        enigmaMachine.EnableBlackCover(true, false, false, false);

        if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
        // if (!dialogueManagerScript.clicked) return;
        encryptionText.SetActive(true);
        storyHelper.HelperBlackFlap(false);


        // TEMP to interact with keys and power
        enigmaMachine.EnableKey(true, true, true, true);
        enigmaMachine.EnableBlackCover(false, true, true, false);
        // enigmaMachine.EnableBlackCover(true, false, false, false);
        // AddToQueue("P10_ENCRYPT_Encrypting1");
        // AddToQueue("P10_ENCRYPT_Encrypting2");
        // dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_EncryptMessage");

        P10wrongKeyPress = true;
        P10wrongDialogue = true;
        P10fixRotorOnly = true;


        currentFunction = P10_ENCRYPT_EncryptingWord;
        P10_ENCRYPT_EncryptingWord();
    }



    private bool P10encryptSetUp = false;
    private bool P10stillOnRotorWindow = false;
    private bool P10wrongKeyPress = false;
    private bool P10wrongDialogue = false;
    private bool P10correctKeyPress = false;
    private bool P10fixRotorOnly = true;

    [SerializeField] private string P10plainText = "THIRDXPLATOONXRETREATINGX";
    private int P10currentIndex = 0;
    private bool P10blackFlapOpen = true;

    private int P10lightTurnOffIndex = 7;

    private int P10cutOffIndex = 11;

    private void P10_ENCRYPT_EncryptingWord()
    {
        if (!P10encryptSetUp)
        {
            storyHelper.HelperPowerLever(false);
            storyHelper.HelperRotorWindow(false);
            storyHelper.HelperReflectorHolder(false);
            storyHelper.HelperBlackFlap(false);
            enigmaMachine.EnableKey(true, true, true, true);   
            LampTestingScript.Instance.brokenBulbTested = false; 
            P10encryptSetUp = true;
        }

        if (P10holdDownKey && !P10wrongKeyPress)
        { 
            enigmaMachine.UpdateAllKeysHoldDown(true);
        }
        else
        {
            if (virtualCamera.cameraKeyBoard.Priority <= virtualCamera.cameraOverall.Priority) 
            {
                enigmaMachine.EnableKey(true, true, true, true);    
            }
            else
            {
                enigmaMachine.EnableKey(true, true, true, false);
            }
        } 


        if (P10blackFlapOpen)
        {
            P10blackFlapOpen = P10checkBlackFlapOpen();
        }

        if (P10stillOnRotorWindow)
        {
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
            {
                SetWindowPulse(true);
                enigmaMachine.EnableBlackCover(false, true, false, false);
            }
            else
            {
                P10stillOnRotorWindow = false;
                SetWindowPulse(false);
                enigmaMachine.EnableBlackCover(false, false, false, false);
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_EncryptMessage");
            }
            return;
        }

         if (KeyInputManagerScript.Instance.noKeyPressed || (P10holdDownKey && KeyInputManagerScript.Instance.keyHeldDownList.Count > 0))
        {
            
            if (P10wrongKeyPress)
            {
                print("abcde WRONG LETTER CLICKED ");
                if (!P10wrongDialogue)
                {
                    P10wrongLetterDialogue();
                    P10wrongDialogue = true;
                }
                P10wrongKeyPress = WrongInput(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING);
                if (!P10wrongKeyPress)
                {
                    // if (P10holdDownKey) enigmaMachine.UpdateAllKeysHoldDown(true);
                    // else enigmaMachine.EnableKey(true, true, true, true);
                    P10stillOnRotorWindow = true;
                    P10wrongDialogue = false;
                }
            }
            else if (P10correctKeyPress)
            {
                print("abcde CORRECT LETTER CLICKED ");
                if (P10currentIndex == (P10bulbBreakingInt-1) && !P10finishedFixingBulb)
                {
                    KeyInputManagerScript.Instance.breakNextBulb = true;
                    P10holdDownKey = true;
                    enigmaMachine.UpdateAllKeysHoldDown(true);
                }
                else if (P10currentIndex == P10bulbBreakingInt && !P10finishedFixingBulb)
                {
                    currentFunction = P10_ENCRYPT_BrokenBulb;
                    P10holdDownKey = false;
                    dialogueManagerScript.clicked = false;
                    return;
                }
                else if (P10currentIndex % 5 == 1)
                {
                    StartCoroutine(ExplosionSequence());
                }
                P10currentIndex++;
                SetNewRotorPosition();
                P10correctKeyPress = false;
            }
        }
        if (P10currentIndex == P10lightTurnOffIndex)
        {
            StartCoroutine(TurnOffLight());
        }

        if (P10currentIndex >= P10cutOffIndex)
        {
            print($"P10 Values: P10currentIndex {P10currentIndex} P10cutOffIndex {P10cutOffIndex} P10lightTurnOffIndex {P10lightTurnOffIndex}");
            // finish ehre
            AddToQueue("P10_ENCRYPT_CutOff1");
            AddToQueue("P10_ENCRYPT_CutOff2");
            nextFunction = P11_EVACUATE;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P11_EVACUATE_HEADER_Evacuate", "P11_EVACUATE_BODY_Evacuate");

        }

        if (P10correctKeyPress || P10wrongKeyPress) return;
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 0 || (P10holdDownKey && KeyInputManagerScript.Instance.keyHeldDownList.Count > 0))
        {

            P10correctKeyPress = P10CheckCorrectKeyPress(!P10holdDownKey);
            P10wrongKeyPress = !P10correctKeyPress;
        }
    }

    private bool P10checkBlackFlapOpen()
    {
        if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        { 
            storyHelper.HelperBlackFlap(true);
            return true;
        }
        else 
        {
            storyHelper.HelperBlackFlap(false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
        }
        return false;
    }


    private void P10wrongLetterDialogue()
    {
        AddToQueue(P10wrongKey + P10wrongKeyInt);
        AddToQueue(P10fixRotor + P10fixRotorInt);
        P10wrongKeyInt++;
        if(P10wrongKeyInt > 6) P10wrongKeyInt = 1;
        P10fixRotorInt++;
        if(P10fixRotorInt > 5) P10fixRotorInt = 1;
        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        if (P10fixRotorOnly)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_RollRotorBack");
            P10fixRotorOnly = false;
        }
        else MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_WrongLetter");
    }

    private bool P10CheckCorrectKeyPress(bool appendNewLetter=true)
    {
        char character;
        foreach(int characterInt in KeyInputManagerScript.Instance.keyHeldDownList)
        {
            character = (char)(characterInt + 'A');
            if (character == P10plainText[P10currentIndex])
            {
                dialogueTextScript.HideDialogueBox();
                P10correctKeyPress = true;
                if (appendNewLetter) AddToCipherText(P10plainText[P10currentIndex], true, true);
                return true;
            }
        }
        return false;
    }







    private bool P10holdDownKey = false;
    private bool P10setDialogue = false; 
    private bool P10wrongMethod = false;
    private int P10wrongMethodInt = 1;
    private char P10brokenBulbChar;
    private bool P10releaseKey = false;
    private bool P10fixingRotor = false;
    private bool P10fixedRotor = false;
    private bool P10brokenBulbTested = false;
    private char P10defaultHoldDownKey = 'Q';
    private bool P10correctMethod = false;
    private bool P10keyPressCarryOn = true;
    private BulbScript P10brokenBulb;

    private void P10_ENCRYPT_BrokenBulb()
    {
        
        P10SetDialogue();
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 0 && P10keyPressCarryOn) {
            enigmaMachine.UpdateAllKeysHoldDown(true, true);
             if (dialogueManagerScript.clicked)
            {
                enigmaMachine.UpdateAllKeysHoldDown(true, false);
            }
            return;
        }        
        P10keyPressCarryOn = false;
        // teaching how to do the proper method
        if (P10wrongMethod)
        {
            print($"ZXCVB {P10wrongMethod}");
            int placeholder = 0;
            // Move forward when lid closed
            if (P10wrongMethodInt == 1)
            {
                enigmaMachine.EnableKey(true, true, true, false);
                storyHelper.HelperBlackFlap(true);
                if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
                storyHelper.HelperBlackFlap(false);
                enigmaMachine.EnableBlackCover(false, true, false, false);
            }
            // Move forward when rotor fixed
            else if (P10wrongMethodInt == 2)
            {
                // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
                SetWindowPulse(true, true, false);
                // TEMP rotors set to default position
                EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);

                // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
                // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                print("EXITED ROTOR FIXING");
                DisableRotor();
                // enigmaMachine.EnableRotors(false, false, false, false, false, false);
                enigmaMachine.EnableSingleKey(P10defaultHoldDownKey, true, true);
                storyHelper.HelperKeySingle(P10defaultHoldDownKey, true, true);
                AddToQueue("P10_ENCRYPT_BrokenBulbExplain3");
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
            }
            // Move forward when Q is pressed
            else if (P10wrongMethodInt == 3)
            {
                SetWindowPulse(true, false, true);
                if (KeyInputManagerScript.Instance.noKeyPressed) return;
                storyHelper.HelperKeySingle(P10defaultHoldDownKey, false, false);
                AddToQueue("P10_ENCRYPT_BrokenBulbExplain4");
                AddToQueue("P10_ENCRYPT_BrokenBulbExplain5");
                enigmaMachine.EnableKey(true, true, true, true);
                enigmaMachine.EnableSingleKey(P10defaultHoldDownKey, true, true);
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
            }
            // Move forward when the correct key is found and enable only the single bulb
            else if (P10wrongMethodInt == 4)
            {
                if (!dialogueManagerScript.clicked) return;
                int keyPressed = P10CheckRightKeyPressed();
                if (keyPressed != -1)
                {
                    AddToQueue("P10_ENCRYPT_BrokenBulbExplain6");
                    P10wrongMethodInt++;
                    dialogueManagerScript.cutInDialogue = true;
                    dialogueManagerScript.clicked = false;
                    P10brokenBulbChar = (char)(keyPressed + 'A');
                    enigmaMachine.EnableSingleKey(P10defaultHoldDownKey, false, false);
                    enigmaMachine.EnableSingleKey((char)(keyPressed + 'A'), true, true);
                }
                return;
            }
            // Move forward when no keys pressed and enable everything
            else if (P10wrongMethodInt == 5)
            {
                if (!dialogueManagerScript.clicked) return;
                enigmaMachine.EnableKey(true, true, true, true);
                if (!KeyInputManagerScript.Instance.noKeyPressed) return;
                enigmaMachine.EnableKey(false, false, false, true);
                enigmaMachine.EnableBlackCover(true, false, false, false);
                storyHelper.HelperBlackFlap(true);
                if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
                storyHelper.HelperBlackFlap(false);
                enigmaMachine.EnableBlackCover(false, false, false, false);
                enigmaMachine.EnableBulb(false, false, false, true);
                enigmaMachine.EnableSingleBulb(P10brokenBulbChar, true);
                storyHelper.HelperBulbSingle(P10brokenBulbChar, true);
                enigmaMachine.EnableBin(true);
                enigmaMachine.EnableSpareBulb(true);
            }
            // Move forward when fixed light bulb and only make lid interactble
            else if (P10wrongMethodInt == 6)
            {
                if (!BulbManager.Instance.bulbFixed) return;
                storyHelper.HelperBulbSingle(P10brokenBulbChar, false);
                enigmaMachine.DisableAllInteractable();
                enigmaMachine.EnableBlackCover(true, false, false, false);
                enigmaMachine.EnableKey(false, false, false, true);
                enigmaMachine.EnableBulb(false, false, false, true);
                if (P10correctMethod)
                {
                    AddToQueue("P10_ENCRYPT_FixedProperly1");
                    AddToQueue("P10_ENCRYPT_FixedProperly2");
                }
                else
                {
                    AddToQueue("P10_ENCRYPT_FixedBulbSlowly");
                }
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
                LampTestingScript.Instance.numberOfTries = 0;
            }
            // Move forward when lid is closed and then back to encrypting
            else if (P10wrongMethodInt == 7)
            {
                storyHelper.HelperBlackFlap(true, true);
                if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
                AddToQueue("Pause");
                storyHelper.HelperBlackFlap(false);
                
                dialogueManagerScript.cutInDialogue = true;
                dialogueManagerScript.clicked = false;
                placeholder = 1;
                print($"PRINTING DIALOUGE {placeholder}");
            }
            else if (P10wrongMethodInt == 8 && dialogueManagerScript.clicked)
            {
                AddToQueue("P10_ENCRYPT_FixingRotor");
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_RollRotorBack");
                dialogueManagerScript.cutInDialogue = true;
                print($"PRINTING UPDATING CURRENT FUNCTION {placeholder}");
                currentFunction = P10_ENCRYPT_EncryptingWord;
                dialogueManagerScript.clicked = false;
                P10wrongKeyPress = true;
                P10finishedFixingBulb = true;
                P10wrongDialogue = true;
                P10correctKeyPress = false;
                // abcde
                print("abcde ROTOR NOT CORRECT ");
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


        P10CheckWrongMethod();
        P10CheckRotor();
        P10CheckKeyPress(); 

        if (!P10TestedUpBrokenBulb()) return;

        AddToQueue("P10_ENCRYPT_BrokenBulbRandom1");
        AddToQueue("P10_ENCRYPT_BrokenBulbRandom2");
        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        P10wrongMethod = true;
        P10wrongMethodInt = 6;
        enigmaMachine.EnableSpareBulb(true);
    }

    private void P10SetDialogue()
    {
        if (!P10setDialogue)
        {
            AddToQueue("P10_ENCRYPT_BrokenBulbOpening1");
            AddToQueue("P10_ENCRYPT_BrokenBulbOpening2");
            P10setDialogue = true;
            enigmaMachine.EnableBlackCover(true, true, false, false);
            enigmaMachine.EnableBulb(true, true, true, true);
            enigmaMachine.EnableSpareBulb(false);
            enigmaMachine.EnableBin(false);
            enigmaMachine.EnableKey(true, true, true, true);
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P10releaseKey = false;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_ReplaceBulb");
        }
    }

    private void P10CheckRotor()
    {
        if (virtualCamera.cameraRotorWindow.Priority <= virtualCamera.cameraOverall.Priority)
        {
            DisableRotor();
            return;
        }
        EnableRotor(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST);
        if (!P10fixedRotor) enigmaMachine.EnableBlackCover(false, false, false, false);
        P10fixingRotor = true;
        print($"[][][] CHECKING ROTOR combination {rotorLPositionMOVING}, {rotorMPositionMOVING}, {rotorRPositionMOVING}");
        if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return; 
        print("[][][] ROTOR CORRECT");
        enigmaMachine.EnableBlackCover(false, true, false, false);
        P10fixingRotor = false;
        P10fixedRotor = true;
    }

    private void P10CheckWrongMethod()
    {
        if (LampTestingScript.Instance.numberOfTries >= 2 && !PlayerPickUpScript.Instance.heldObject && !P10brokenBulbTested)
        {
            P10wrongMethod = true;
            AddToQueue("P10_ENCRYPT_BrokenBulbExplain1");
            AddToQueue("P10_ENCRYPT_BrokenBulbExplain2");
            virtualCamera.ActivateCameraOverall();
            enigmaMachine.DisableAllInteractable();
            enigmaMachine.EnableBlackCover(true, false, false, false);
            enigmaMachine.EnableKey(false, false, false, true);
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
        }
    }

    private void P10CheckKeyPress()
    {

        if (KeyInputManagerScript.Instance.keyHeldDownList.Count <= 0) return;

        // Key is pressed

        if (!P10fixedRotor)
        {
            virtualCamera.ActivateCameraOverall();
            AddToQueue("P10_ENCRYPT_BrokenBulbEarlyKeyPress1");
            AddToQueue("P10_ENCRYPT_BrokenBulbEarlyKeyPress2");
            AddToQueue("P10_ENCRYPT_BrokenBulbEarlyKeyPress3");
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P10wrongMethod = true;
            P10wrongMethodInt = 1;
            enigmaMachine.EnableBulb(false, false, false, false);
            enigmaMachine.EnableSpareBulb(false);
            return;
        } 

        char character = (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A');;
        enigmaMachine.EnableSingleKey(character, true, true);
        P10defaultHoldDownKey = character; 
        P10wrongMethod = true;
        P10wrongMethodInt = 4;
        P10correctMethod = true;
        AddToQueue("P10_ENCRYPT_BrokenBulbProperMethod1");
        AddToQueue("P10_ENCRYPT_BrokenBulbProperMethod2");
        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        enigmaMachine.EnableBulb(false, false, false, false);
    }

    private int P10CheckRightKeyPressed()
    {
        foreach (int keyPressed in KeyInputManagerScript.Instance.keyHeldDownList)
        {
            print($"QWERTY {(((char)(keyPressed + 'A')).ToString()).ToString()}    {(char)(GameManagerScript.Instance.FindEncryptedText(((char)(keyPressed + 'A')).ToString())+'A')}    {P10plainText[P10currentIndex]}");
            if((char)(GameManagerScript.Instance.FindEncryptedText(((char)(keyPressed + 'A')).ToString())+'A') == P10plainText[P10currentIndex])
            {
                return keyPressed;
            }
        }
        return -1;
    }

    private bool P10TestedUpBrokenBulb()
    {
        if (!LampTestingScript.Instance.brokenBulbTested && !P10brokenBulbTested) return false;
        if (!LampTestingScript.Instance.bulbEquipped && P10brokenBulb == null) return false;
        if (LampTestingScript.Instance.bulbEquipped) P10brokenBulb = LampTestingScript.Instance.bulbEquipped;
        enigmaMachine.DisableAllInteractable();
        enigmaMachine.EnableSingleBulb(P10brokenBulb, true);
        P10brokenBulbTested = true;
        UpdateBinState();
        return true;
    }

    private void UpdateBinState()
    {
        if (!LampTestingScript.Instance.brokenBulbTested)
        {
            enigmaMachine.EnableBin(false);
            return;
        }
        enigmaMachine.EnableBin(true);
    }

    private IEnumerator TurnOffLight()
    {
        yield return new WaitForSeconds(0.2f + UnityEngine.Random.Range(0f, 0.2f));
        WarSoundScript.Instance.PlaySingleExplosionSound();

        yield return new WaitForSeconds(0.5f+ UnityEngine.Random.Range(0f, 0.1f));
        deskLamp.FlickLightSwitch();
    }


    public Button evacuateButton;
    public KeySheetScript keySheet;
    private bool P11Setup = false;
    private bool evacuatePressed = false;

    // private RotorSwappingControllerScript rotorSwappingScript = RotorSwappingControllerScript.Instance;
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
            // COMMENT
            GameManagerScript.Instance.RemoveAllLockPlugBoardObjectDictionary();
            enigmaMachine.EnablePlugState(true, true, true);

            RotorSwappingControllerScript.Instance.rotorShuffled = false;
            P11Setup = true;
            // MeldeblockUIScript.Instance.HideAndShowNewMessage("P11_EVACUATE_HEADER_Evacuate", "P11_EVACUATE_BODY_Evacuate");
        }
        P11enableInteraction();

        if (!evacuatePressed) return;
        evacuatePressed = false;
        print("GETTING ROTOR SHUFFLING");
        rotorShuffled = RotorSwappingControllerScript.Instance.rotorShuffled;
        print($"AFTER GETTING ROTOR SHUFFLING: {RotorSwappingControllerScript.Instance.rotorShuffled} AND {rotorShuffled}");
        plugBoardUnplugged = GameManagerScript.Instance.PlugBoardUnplugged();

        if (!rotorShuffled || !keySheet.keySheetDestroyed ||!plugBoardUnplugged || GameManagerScript.Instance.powerOn)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P11_EVACUATE_HEADER_Evacuate", "P11_EVACUATE_BODY_Mistakes");
            badEnd = true;
            AddToQueue("P11_EVACUATE_Overall1");
            AddToQueue("P11_EVACUATE_Overall2");
            if (!rotorShuffled)
            {
                AddToQueue("P11_EVACUATE_RotorShuffle");
                MeldeblockUIScript.Instance.ShowMessageCSV("SKIP", "P11_EVACUATE_BODY_RotorShuffle", true);
            }
            if (!keySheet.keySheetDestroyed)
            {
                AddToQueue("P11_EVACUATE_PinkSheet1");
                AddToQueue("P11_EVACUATE_PinkSheet2");
                MeldeblockUIScript.Instance.ShowMessageCSV("SKIP", "P11_EVACUATE_BODY_PinkSheet", true);

            }
            if (!plugBoardUnplugged)
            {
                AddToQueue("P11_EVACUATE_PlugBoard1");
                AddToQueue("P11_EVACUATE_PlugBoard1");
                MeldeblockUIScript.Instance.ShowMessageCSV("SKIP", "P11_EVACUATE_BODY_PlugBoard", true);
            }
            if (GameManagerScript.Instance.powerOn)
            {
                AddToQueue("P11_EVACUATE_Power");
                MeldeblockUIScript.Instance.ShowMessageCSV("SKIP", "P11_EVACUATE_BODY_PowerOff", true);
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

    private void P11enableInteraction()
    {
        if (!AnimationHandlerScript.Instance.ReturnReflectorState())
        {
            enigmaMachine.EnableRotors(true, true, true, true, true, true);
            enigmaMachine.EnableBlackCover(false, false, false, true);
            enigmaMachine.EnableWoodenBox(false, true);
            enigmaMachine.EnableKeySheet(false);
            enigmaMachine.EnableKey(false, false, false, false);
        }
        else if (virtualCamera.cameraPlugBoard.Priority > virtualCamera.cameraOverall.Priority)
        {
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            enigmaMachine.EnableBlackCover(false, false, false, false);
            enigmaMachine.EnableWoodenBox(false, true);
            enigmaMachine.EnableKeySheet(false);
            enigmaMachine.EnableKey(false, false, false, true);
        }
        else if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            enigmaMachine.EnableRotors(true, true, true, true, true, true);
            enigmaMachine.EnableBlackCover(true, false, false, true);
            enigmaMachine.EnableWoodenBox(false, true);
            enigmaMachine.EnableKeySheet(true);
            enigmaMachine.EnableKey(false, false, false, true);
        }
        else if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            DisableRotor();
            enigmaMachine.EnableBlackCover(true, false, true, false);
            enigmaMachine.EnableWoodenBox(true, true);
            enigmaMachine.EnableKeySheet(true);
            enigmaMachine.EnableKey(false, false, false, true);
        }
        if (PlayerPickUpScript.Instance.heldObject && PlayerPickUpScript.Instance.heldObject.GetComponent<KeySheetScript>() != null)
        {
            enigmaMachine.EnableWaterBucket(true);
        }
        else
        {
            enigmaMachine.EnableWaterBucket(false);
        }
    }

    public void Evacuate()
    {
        evacuatePressed = true;
    }

}