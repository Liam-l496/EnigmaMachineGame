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
    public const string SET_COMBINATION_THIRD = "III";
    public const string SET_COMBINATION_SECON = "I";
    public const string SET_COMBINATION_FIRST = "V";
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

    void Awake()
    {
        dialogueTextScript = GetComponent<DialogueTextScript>();
    }

    void Start()
    {
        dialogueManagerScript = GetComponent<DialogueManagerScript>();
        // TEMP
        AddToQueue("Pause");
        currentFunction = P01_INTRO_001SETTING;
        // currentFunction = P05_PLUG_ExplanationAfter;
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

    private bool WrongInput(int rotorThird, int rotorSecon, int rotorFirst)
    {

        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
        {
            
        }
        return true;
    }

    private void EnableRotor()
    {
        
    }












        // if (!P04encryptSetup)
        // {
        //     storyHelper.HelperPowerLever(false);
        //     storyHelper.HelperRotorWindow(false);
        //     storyHelper.HelperReflectorHolder(false);
        //     storyHelper.HelperBlackFlap(false);
        //     P04encryptSetup = true;
        // }

        // // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
        // if (P004WrongLetterDown) 
        // {
        //     enigmaMachine.EnableKey(false, false, false, true);
        //     SetWindowPulse(true, true, false);
        //     enigmaMachine.EnableBlackCover(false, true, false, false);
        // }
        // else
        // {
        //     enigmaMachine.EnableKey(true, true, true, false);
        //     enigmaMachine.EnableBlackCover(false, false, false, false);
        //     SetWindowPulse(true, false, true);
        // }

        // if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
        // {
        //     enigmaMachine.EnableBlackCover(false, true, false, false);
        //     if (P004WrongLetterDown)
        //     {
        //         enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
        //     }
        // }
        // else
        // {
        //     enigmaMachine.EnableRotors(false, false, false, false, false, false);
        // }

        // if (KeyInputManagerScript.Instance.noKeyPressed)
        // {
        //     if (P004WrongLetterDown)
        //     {
        //         if (!RotorRewindTaskShown) 
        //         {
        //             MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_EncryptWETTER", "P04_DEMO_BODY_RotorSettings2");
        //             RotorRewindTaskShown = true;
        //         }

        //         // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
        //         // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
        //         if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
        //         print("EXITED ROTOR FIXING");
        //         enigmaMachine.EnableRotors(false, false, false, false, false, false);
        //         P004WrongLetterDown = false;
        //         AddToQueue("P04_DEMO_IncorrectKeyPress2");
        //         dialogueManagerScript.cutInDialogue = true;
        //         MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_EncryptWETTER", "P04_DEMO_BODY_EncryptWETTER");
        //         RotorRewindTaskShown = false;
        //     }
        // }

        // // More than 1 letter pressed at once
        // if (KeyInputManagerScript.Instance.keyHeldDownList.Count > 1 && !MultipleLetterDown)
        // {
        //     AddToQueue("P02_TYPING_TypingFast");
        //     MultipleLetterDown = true;
        //     dialogueManagerScript.cutInDialogue = true;
        // }
        // // Wrong letter pressed
        // // Need to rewind rotor
        // if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') != WETTERarray.Peek() && !LetterClicked)
        // {
        //     P004WrongLetterDown = true;
        //     if (!WrongLetterDown) {
        //         AddToQueue("P02_TYPING_WrongLetter");
        //     }
        //     AddToQueue("P04_DEMO_IncorrectKeyPress");
        //     if (GameManagerScript.Instance.spinRotor2 && GameManagerScript.Instance.spinRotor3)
        //     {
        //         AddToQueue("P04_DEMO_IncorrectKeyPressOneTwoThreeRotor");
        //     }
        //     else if (GameManagerScript.Instance.spinRotor2)
        //     {
        //         AddToQueue("P04_DEMO_IncorrectKeyPressOneTwoRotor");
        //     }
        //     else
        //     {
        //         AddToQueue("P04_DEMO_IncorrectKeyPressOneRotor");
        //     }
        //     WrongLetterDown = true;
        //     dialogueManagerScript.cutInDialogue = true;
        //     // TEMP may spring the wrong letter immediately
        //     enigmaMachine.EnableKey(false, false, false, true);
        // }

        // // Correct Key Pressed
        // else if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')  == WETTERarray.Peek() && !LetterClicked)
        // {
        //     dialogueTextScript.HideDialogueBox();
        //     rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
        //     rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
        //     rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
        //     print($"{((char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')).ToString()}");
        //     print($"{(char)GameManagerScript.Instance.FindEncryptedText(((char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')).ToString())}");
        //     TextBoxManagerScript.Instance.AddColourCipherText(((char)(GameManagerScript.Instance.FindEncryptedText(WETTERarray.Peek().ToString()) + 'A')).ToString());
        //     TextBoxManagerScript.Instance.IncrementColourPlainText(1);
        //     WETTERarray.Dequeue();
        // }
        // // Check that the rotor is back to the correct position
        // // else if (P004WrongLetterDown && CorrectRotorPosition(rotorL, rotorM, rotorR, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING))
        // // {
        // //     AddToQueue("P04_DEMO_IncorrectKeyPress2");
        // //     dialogueManagerScript.cutInDialogue = true;
        // //     P004WrongLetterDown = false;
        // // }

        // if (WETTERarray.Count == 0)
        // {
        //     print("Completed WETTER");
        //     AddToQueue("P04_DEMO_Complete");
        //     AddToQueue("P05_PLUG_Opening1");
        //     nextFunction = P05_PLUGBOARD_Intro;
        //     dialogueManagerScript.newDialogue = true;
        //     dialogueManagerScript.clicked = false;
        //     MeldeblockUIScript.Instance.Hide();
        //     return;
        // }

        // LetterClicked = KeyInputManagerScript.Instance.keyHeldDownList.Count > 0;
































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
        // enigmaMachine.EnableBlackCover(false, false, true, false);
        // enigmaMachine.EnableKey(true, true, true, false);

        if (AnimationHandlerScript.Instance.ReturnWoodenLidState()) {
            AddToQueue("P01_INTRO_FirstInteraction1");
            AddToQueue("P01_INTRO_FirstInteraction2");
            nextFunction = P01_INTRO_FirstInteraction;
            dialogueManagerScript.newDialogue = true;
            print("MOVING TO INTERACTION");
            // MeldeblockUIScript.Instance.ShowMessage("STARTING HEADER AAAAAAAAAAAA AAAAAAAAAA AAAAAAAAAAA VVVVVVVVVVVVVVVVV BBBBBBBBBBB", "Some body here");
            MeldeblockUIScript.Instance.ShowMessageCSV("P01_INTRO_HEADER_TypeInstruction", "P01_INTRO_BODY_TypeInstruction1");
            // storyHelper.HelperAllKeys(true);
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
        storyHelper.HelperKeySingle('A');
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
            print("HELLO");

            TextBoxManagerScript.Instance.AddColourCipherText(((char)(GameManagerScript.Instance.FindEncryptedText(KLAPPEarray.Peek().ToString())+'A')).ToString());
            TextBoxManagerScript.Instance.IncrementColourPlainText(1);
            dialogueTextScript.HideDialogueBox();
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

    private bool P02lastLetterSetUp = false;

    private void P02_TYPING_LastLetter()
    {
        if (!P02lastLetterSetUp)
        {
            enigmaMachine.EnableKey(true, true, true, false);
            enigmaMachine.EnableSingleKey(lastLetter, true, true);
            P02lastLetterSetUp = true;
        }
        if (dialogueManagerScript.clicked)
        {
            enigmaMachine.EnableSingleKey(lastLetter, true, false);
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
            nextFunction = P03_MECHANISM_OpenBlackCover;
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
        // TEMP CHanged nextFunction to ending animation
            // nextFunction = P03_MECHANISM_OpeningRotor;
            nextFunction = P03_MECHANISM_Closing;
            // TEMP got rid of helper
            // storyHelper.HelperBlackFlap(false);
            // storyHelper.HelperRotor(true, true);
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
                AddToQueue("P03_MECHANISM_OpeningRotor2");
                AddToQueue("P03_MECHANISM_OpeningRotor3");
                nextFunction = P03_MECHANSIM_ActuatorBar;
                dialogueManagerScript.newDialogue = true;
                // TEMP highlighting the notch
                // OutlineHelper.SetOutline(notchGameObject, Color.green);
                // ObjectFadeManager.FadeObject(notchGameObject, 2f);
            }
        }
    }


    private bool P03actuatorSetup = false;
    private int P03actuatorInt = 1;
    public GameObject ActuatorBar;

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
            AddToQueue("P03_MECHANISM_ActuatorBar1");
            AddToQueue("P03_MECHANISM_ActuatorBar2");
            dialogueManagerScript.cutInDialogue = true;
            dialogueManagerScript.clicked = false;
            P03actuatorSetup = true;
            return;
        }

        if (P03actuatorInt == 1)
        {
            ObjectFadeManager.FadeObject(LeftWoodenWall);
            ObjectFadeManager.FadeObject(LeftBlackWall);
            // declutterAnimator.AnimateUp(declutterAnimator.LiftUpForKeyPress);
            virtualCamera.ActivateCameraLeftSide();
            AddToQueue("P03_MECHANISM_ActuatorBar3");
            AddToQueue("P03_MECHANISM_ActuatorBar4");
        }
        else if (P03actuatorInt == 2)
        {
            // do the everything moving up animation here
            declutterAnimator.AnimateUp(declutterAnimator.rotor2);
            declutterAnimator.AnimateUp(declutterAnimator.rotor3);
            declutterAnimator.AnimateUp(declutterAnimator.reflector);
            virtualCamera.ActivateActuatorBarLight(true);
            declutterAnimator.AnimateDown(declutterAnimator.actuatorBarLight);
            declutterAnimator.AnimateUp(declutterAnimator.RowKeysTop);
            declutterAnimator.AnimateUp(declutterAnimator.RowKeysMid);
            declutterAnimator.AnimateUp(declutterAnimator.RowKeysBot);
            declutterAnimator.AnimateUp(declutterAnimator.LiftUpForKeyPress);
            AddToQueue("P03_MECHANISM_ActuatorBar5");
        }
        else if (P03actuatorInt == 3)
        {
            if (declutterAnimator.CurrentlyInAnimation) return;
            AddToQueue("P03_MECHANISM_ActuatorBar6");
            AddToQueue("P03_MECHANISM_ActuatorBar7");
        }
        else if (P03actuatorInt == 4)
        {
            AddToQueue("P03_MECHANISM_ActuatorBar8");
            OutlineManager.SetOutline(ActuatorBar, highlightColour);
        }
        else if (P03actuatorInt == 5)
        {
            AddToQueue("P03_MECHANISM_ActuatorBar9");
            enigmaMachine.EnableSingleKey('A', true, true);
            storyHelper.HelperKeySingle('A', true, true);
        }
        // Change here
        else if (P03actuatorInt == 6)
        {
            // storyHelper.HelperKeySingle('A', true, true);
            // OutlineManager.PulseOutline(Akey, highlightColour);
            if (KeyInputManagerScript.Instance.noKeyPressed) return;
            AddToQueue("P03_MECHANISM_ActuatorBar10");
            enigmaMachine.EnableSingleKey('Q', true, true);
            storyHelper.HelperKeySingle('Q', true, true);
            storyHelper.HelperKeySingle('A', false, false);
            // AddToQueue("P03_MECHANISM_ActuatorBar7");
        }
        else if (P03actuatorInt == 7)
        {
            // storyHelper.HelperKeySingle('Q', true, true);
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count <= 1) return;
            AddToQueue("P03_MECHANISM_ActuatorBar11");
            AddToQueue("P03_MECHANISM_ActuatorBar12");
            storyHelper.HelperKeySingle('Q', false, false);
        }
        else if (P03actuatorInt == 8) 
        {
            enigmaMachine.EnableSingleKey('A', false, false);
            enigmaMachine.EnableSingleKey('Q', false, false);
        }
        else if (P03actuatorInt == 9)
        {
            virtualCamera.ActivateCameraRotorLeftSide();
            AddToQueue("P03_MECHANISM_ActuatorBar13");
        }
        else if (P03actuatorInt == 10)
        {
            enigmaMachine.EnableSingleKey('A', true, true);
            KeyInputManagerScript.Instance.KeyPress("A");
        }
        else if (P03actuatorInt == 11)
        {
            enigmaMachine.EnableSingleKey('Q', true, true);
            KeyInputManagerScript.Instance.KeyPress("Q");
            AddToQueue("P03_MECHANISM_ActuatorBar14");
        }
        else if (P03actuatorInt == 12) 
        {
            KeyInputManagerScript.Instance.KeyRelease("A");
            KeyInputManagerScript.Instance.KeyRelease("Q");
            enigmaMachine.EnableSingleKey('A', false, false);
            enigmaMachine.EnableSingleKey('Q', false, false);
            OutlineManager.RemoveOutline(ActuatorBar);
            AddToQueue("P03_MECHANISM_ActuatorBar15");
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
        ObjectFadeManager.FadeObject(woodenBoxBack, fadeDuration);
        ObjectFadeManager.FadeObject(blackBoxBack, fadeDuration);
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
                // ShowRotorElectricityScript.Instance.StartElectricCurrent('A');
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
                // ShowRotorElectricityScript.Instance.StopElectricCurrent();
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
                // ShowRotorElectricityScript.Instance.StopElectricCurrent();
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
    private void P03_MECHANISM_Reflector()
    {
        if (dialogueManagerScript.clicked)
        {
            if (reflectorMechanismIndex == 1)
            {
                print("MOVING TO ROTOR CAMERA");
                virtualCamera.ActivateCameraReflector();
                declutterAnimator.AnimateDown(declutterAnimator.reflector);
                OutlineManager.SetOutline(reflector, highlightColour);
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
                declutterAnimator.AnimateDown(declutterAnimator.RowKeysTop);
                declutterAnimator.AnimateDown(declutterAnimator.RowKeysMid);
                declutterAnimator.AnimateDown(declutterAnimator.RowKeysBot);
                declutterAnimator.AnimateUp(declutterAnimator.actuatorBarLight);   
                nextFunction = P03_MECHANISM_Closing;
                dialogueManagerScript.newDialogue = true;
                dialogueManagerScript.clicked = false;
                OutlineManager.RemoveOutline(reflector);
                return;
            }
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            reflectorMechanismIndex++;
        }
    }

    private int mechanismClosingIndex = 1;
    private bool P03closingAnimationStop = true;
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
            mechanismClosingIndex++;
            // TEMP activate black cover
            enigmaMachine.EnableBlackCover(true, false, false, false);
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            declutterAnimator.AnimateDown(declutterAnimator.LiftUpForKeyPress);
            return;
        }
        else if (declutterAnimator.CurrentlyInAnimation) return;

        print("DECLUTTER FINISHED");

        if (P03closingAnimationStop)
        {
            enigmaMachine.EnableBlackCover(true, false, false, false);
            P03closingAnimationStop = false;
        }
        if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())
        {
            enigmaMachine.EnableBlackCover(false, false, false, false);
            virtualCamera.ActivateActuatorBarLight(false);
            AddToQueue("P03_MECHANISM_Closing3");
            nextFunction = P04_DEMO_SetUp;
            dialogueManagerScript.newDialogue = true;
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

        if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, WETTER_COMBINATION_THIRD, WETTER_COMBINATION_SECON, WETTER_COMBINATION_FIRST) && !correctingRotor)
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
        dialogueManagerScript.clicked = false;
    }

    private bool rotorPositionsCorrect = false;

    private bool CorrectRotorPosition(string rotorL, string rotorM, string rotorR, int rotorLPosition, int rotorMPosition, int rotorRPosition)
    {
        rotorPositionsCorrect = false;
        RotorMasterScript rotor1 = GameManagerScript.Instance.ReturnRotor(1);
        RotorMasterScript rotor2 = GameManagerScript.Instance.ReturnRotor(2);
        RotorMasterScript rotor3 = GameManagerScript.Instance.ReturnRotor(3);
        print($"{rotor3.rotorName} {rotorL} {rotor2.rotorName} {rotorM} {rotor1.rotorName} {rotorR}");
        if (rotor3.rotorName != rotorL || rotor2.rotorName != rotorM || rotor1.rotorName != rotorR)
        {
            return false;
        }
        rotorPositionsCorrect = true;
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
            AddToQueue("P04_DEMO_EverythingWrong7");
        }
        else if (correctingRotorIndex == 8)
        {
            AddToQueue("P04_DEMO_EverythingWrong8");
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
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_RotorSettings", "P04_DEMO_BODY_RotorSettings1");
            AddToQueue("P04_DEMO_EverythingWrong11");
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
            AddToQueue("P04_DEMO_CorrectRotorAfterTold");
            nextFunction = P04_DEMO_EncryptingWETTER;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            // MeldeblockUIScript.Instance.Hide();
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_EncryptWETTER", "P04_DEMO_BODY_EncryptWETTER");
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
    private bool RotorRewindTaskShown = false;
    private bool P04encryptSetup = false;

    // If wrong input pressed, then do not allow any key input
    public void P04_DEMO_EncryptingWETTER()
    {

        if (!P04encryptSetup)
        {
            storyHelper.HelperPowerLever(false);
            storyHelper.HelperRotorWindow(false);
            storyHelper.HelperReflectorHolder(false);
            storyHelper.HelperBlackFlap(false);
            P04encryptSetup = true;
        }

        // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
        if (P004WrongLetterDown) 
        {
            enigmaMachine.EnableKey(false, false, false, true);
            SetWindowPulse(true, true, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
        }
        else
        {
            enigmaMachine.EnableKey(true, true, true, false);
            enigmaMachine.EnableBlackCover(false, false, false, false);
            SetWindowPulse(true, false, true);
        }

        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
        {
            enigmaMachine.EnableBlackCover(false, true, false, false);
            if (P004WrongLetterDown)
            {
                enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
            }
        }
        else
        {
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
        }

        if (KeyInputManagerScript.Instance.noKeyPressed)
        {
            if (P004WrongLetterDown)
            {
                if (!RotorRewindTaskShown) 
                {
                    MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_EncryptWETTER", "P04_DEMO_BODY_RotorSettings2");
                    RotorRewindTaskShown = true;
                }

                // enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
                // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                print("EXITED ROTOR FIXING");
                enigmaMachine.EnableRotors(false, false, false, false, false, false);
                P004WrongLetterDown = false;
                AddToQueue("P04_DEMO_IncorrectKeyPress2");
                dialogueManagerScript.cutInDialogue = true;
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P04_DEMO_HEADER_EncryptWETTER", "P04_DEMO_BODY_EncryptWETTER");
                RotorRewindTaskShown = false;
            }
        }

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
            // TEMP may spring the wrong letter immediately
            enigmaMachine.EnableKey(false, false, false, true);
        }

        // Correct Key Pressed
        else if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 1 && (char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')  == WETTERarray.Peek() && !LetterClicked)
        {
            dialogueTextScript.HideDialogueBox();
            rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
            rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
            rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
            print($"{((char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')).ToString()}");
            print($"{(char)GameManagerScript.Instance.FindEncryptedText(((char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A')).ToString())}");
            TextBoxManagerScript.Instance.AddColourCipherText(((char)(GameManagerScript.Instance.FindEncryptedText(WETTERarray.Peek().ToString()) + 'A')).ToString());
            TextBoxManagerScript.Instance.IncrementColourPlainText(1);
            WETTERarray.Dequeue();
        }
        // Check that the rotor is back to the correct position
        // else if (P004WrongLetterDown && CorrectRotorPosition(rotorL, rotorM, rotorR, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING))
        // {
        //     AddToQueue("P04_DEMO_IncorrectKeyPress2");
        //     dialogueManagerScript.cutInDialogue = true;
        //     P004WrongLetterDown = false;
        // }

        if (WETTERarray.Count == 0)
        {
            print("Completed WETTER");
            AddToQueue("P04_DEMO_Complete");
            AddToQueue("P05_PLUG_Opening1");
            nextFunction = P05_PLUGBOARD_Intro;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            MeldeblockUIScript.Instance.Hide();
            return;
        }

        LetterClicked = KeyInputManagerScript.Instance.keyHeldDownList.Count > 0;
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
            }
            else
            {
                WindowPulseState = true;
            }
            storyHelper.HelperRotorWindow(WindowPulseState);  
            return;
        }
        else
        {
            WindowPulseState = newState;
        }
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
        }
    }

    private int P05ExplanationBeforeInt = 1;
    private void P05_PLUGBOARD_ExplanationBefore()
    {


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
                    enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
                    enigmaMachine.EnableBlackCover(false, false, false, false);
                }
                else
                {
                    enigmaMachine.EnableRotors(false, false, false, false, false, false);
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
            AddToQueue("P05_PLUG_ExplanationBefore1");
        }
        else if (P05ExplanationBeforeInt == 2)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 1) return;
            enigmaMachine.EnableSingleKey('B', true, true);
            AddToQueue("P05_PLUG_ExplanationBefore2");
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PressB");

        }
        else if (P05ExplanationBeforeInt == 3)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 2) return;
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
            virtualCamera.ActivateCameraPlugBoard();
        }
        else if (P05ExplanationMiddleInt == 2)
        {
            if (!AnimationHandlerScript.Instance.ReturnPlugBoardState()) return;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PlugAB");
            enigmaMachine.EnableBlackCover(false, false, false, false);
            enigmaMachine.EnableWoodenBox(false, false);
            virtualCamera.ActivateCameraPlugBoard();
            enigmaMachine.EnablePlugState(true, true, true);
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

    private int P05ExplanationAfterInt = 0;
    private void P05_PLUG_ExplanationAfter()
    {
        // enigmaMachine.EnableWoodenBox(true, true);
        // TEMP adding in extra enables 
        // enigmaMachine.EnableSingleKey('A', true, true);
        enigmaMachine.EnableBlackCover(false, false, true, false);

        print($"IN AFTER STORY {P05ExplanationAfterInt}");
        
        if (!dialogueManagerScript.clicked) return;
        if (P05ExplanationAfterInt == 0)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PressA");
            enigmaMachine.EnableSingleKey('A', true, true);
            P05ExplanationAfterInt++;
        }
        if (P05ExplanationAfterInt == 1)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 1) return;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P05_PLUG_HEADER_PressAB", "P05_PLUG_BODY_PressB");
            AddToQueue("P05_PLUG_ExplanationAfter1");
            enigmaMachine.EnableSingleKey('B', true, true);
        }
        else if (P05ExplanationAfterInt == 2)
        {
            if (KeyInputManagerScript.Instance.keyHeldDownList.Count < 2) return;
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
            AddToQueue("P06_ELECTRICITY_Opening1");
            enigmaMachine.EnableSingleKey('A', false, false);
            enigmaMachine.EnableSingleKey('B', false, false);
            // nextFunction = P06_ELECTRIC_Opening;
            // TEMP Changed nextFunction to end of ELECTRIC
            nextFunction = P06_ELECTRICITY_Closing;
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

    private int electricInt = -5;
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

    public PlugBoardHighlightScript plugHighlight;

    private void P06_ELECTRIC_Opening()
    {
        // TEMP
        // enigmaMachine.EnableWoodenBox(true, true);
        // enigmaMachine.EnableBlackCover(true, false, true, true);
        // print("IN ELECTRIC SCRIPT");
        if (!dialogueManagerScript.clicked) return;
        if (electricInt == -5)
        {
            AddToQueue("P06_ELECTRICITY_Opening2");
            AddToQueue("P06_ELECTRICITY_Opening3");
            AddToQueue("P06_ELECTRICITY_RollingRotor");
            print("Fading right walls");
            ObjectFadeManager.FadeObject(RightWoodenWall, fadeDuration);
            ObjectFadeManager.FadeObject(RightBlackWall, fadeDuration);
            KeyInputManagerScript.Instance.pauseWire = true;

            // TEMP set rotors to default position
            // rotorLPositionMOVING = 1;
            // rotorMPositionMOVING = 1;
            // rotorRPositionMOVING = 1;
        }
        else if (electricInt == -4)
        {
            // enigmaMachine.EnableBlackCover(false, true, false, false);
            enigmaMachine.EnableKey(false, false, false, true);
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraBlackCoverFlap.Priority) 
            {  
                enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
                enigmaMachine.EnableBlackCover(false, false, false, false);
            }
            else
            {
                enigmaMachine.EnableBlackCover(false, true, false, false);
                enigmaMachine.EnableRotors(false, false, false, false, false, false);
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
        else if (electricInt == -3)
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
        }

        else if (electricInt == -2)
        {
            virtualCamera.ActivateCameraKeySwitchABack();
            // keySwitchAnimationA.OpenKeySwitch();
            // keySwitchAnimationA.ColourKeySwitchTop(true, true);
            // keySwitchAnimationA.ColourKeySwitchMid(true, true);
            // keySwitchAnimationA.ColourKeySwitchBot(true, true);
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore3");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore4");
            // OutlineManager.SetOutline(A_PlateTop, highlightColour);
            // OutlineManager.SetOutline(A_PlateMid, highlightColour);
            // OutlineManager.SetOutline(A_PlateBot, highlightColour);
        }


        /// CHANGE HERE

        else if (electricInt == -1)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore4");
            keySwitchAnimationA.OpenKeySwitch();
        }
        else if (electricInt == 0)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore5");
            keySwitchAnimationA.ColourKeySwitchBot(true, true);
        }
        else if (electricInt == 1)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore6");
            keySwitchAnimationA.ColourKeySwitchMid(true, true);
            keySwitchAnimationA.ColourKeySwitchBot(false);
        }
        else if (electricInt == 2)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore7");
            keySwitchAnimationA.ColourKeySwitchTop(true, true);
            keySwitchAnimationA.ColourKeySwitchMid(false);
        }
        else if (electricInt == 3)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore8");
            virtualCamera.ActivateCameraKeySwitchAFront();
            keySwitchAnimationA.CloseKeySwitch();
            keySwitchAnimationA.ColourKeySwitchTop(false);
        }




        /// CHANGE HERE

        else if (electricInt == 4)
        {
            // virtualCamera.ActivateCameraKeySwitchAFront();
            keySwitchAnimationA.ColourKeySwitchTop(true, true);
            keySwitchAnimationA.ColourKeySwitchMid(true, true);
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore9");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore10");
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore11");
        }
        else if (electricInt == 5)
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
                keySwitchAnimationA.ColourKeySwitchBot(true, true);
                AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchBefore12");
                OutlineManager.RemoveOutline(Akey);
            }
            else
            {
                return;
            }
        }
        else if (electricInt == 6)
        {
            keySwitchAnimationA.CloseKeySwitch();
            keySwitchAnimationA.ColourKeySwitchTop(false);
            keySwitchAnimationA.ColourKeySwitchMid(false);
            keySwitchAnimationA.ColourKeySwitchBot(false);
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
            keySwitchAnimationA.ColourKeySwitchBot(true, true);
            keySwitchAnimationA.ColourKeySwitchMid(true, true);
            AddToQueue("P06_ELECTRICITY_ExplanationBattery3");
            AddToQueue("P06_ELECTRICITY_ExplanationBattery4");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 0);
        }
        else if (electricInt == 9) {
            virtualCamera.ActivateCameraPowerToSwitchLeft();
            keySwitchAnimationA.ColourKeySwitchMid(false);
            keySwitchAnimationA.ColourKeySwitchBot(false);
            AddToQueue("P06_ELECTRICITY_ExplanationBattery5");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 10)
        {
            virtualCamera.ActivateCameraPowerToSwitchRight();
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore1");
            OutlineManager.RemoveOutline(A_PlateTop);
            OutlineManager.RemoveOutline(A_PlateMid);
            OutlineManager.RemoveOutline(A_PlateBot);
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
            plugHighlight.HighlightPlugA(true, true);
            virtualCamera.ActivateCameraPlugBoardA();
            virtualCamera.ActivateCameraPlugboardALight(true);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore3");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 14)
        {
            virtualCamera.ActivateCameraPlugBoard();
            virtualCamera.ActivateCameraPlugboardALight(false);
            ObjectFadeManager.FadeObject(PlugBoardWall, fadeDuration);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore4");
        }
        else if (electricInt == 15) {
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore5");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 16)
        {
            plugHighlight.HighlightPlugB(true, true);
            virtualCamera.ActivateCameraPlugBoardB();
            virtualCamera.ActivateCameraPlugboardBLight(true);
            AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore6");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
            // AddToQueue("P06_ELECTRICITY_ExplanationPlugBoardBefore5");
            // KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 17)
        {
            virtualCamera.ActivateCameraPlugboardBLight(false);
            virtualCamera.ActivateCameraSwitchToPlug();
        }
        else if (electricInt == 18)
        {
            virtualCamera.ActivateCameraRotorZoomIn();
            plugHighlight.HighlightPlugA(false);
            plugHighlight.HighlightPlugB(false);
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
            plugHighlight.HighlightPlugL(true, true);
            virtualCamera.ActivateCameraPlugBoardL();
            virtualCamera.ActivateCameraPlugboardLLight(true);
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
            virtualCamera.ActivateCameraPlugboardLLight(false);
            plugHighlight.HighlightPlugL(false);
            virtualCamera.ActivateCameraKeySwitchLBack();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter1");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
            OutlineManager.SetOutline(L_PlateTop, highlightColour);
            OutlineManager.SetOutline(L_PlateMid, highlightColour);
            OutlineManager.SetOutline(L_PlateBot, highlightColour);
        }
        else if (electricInt == 23)
        {
            virtualCamera.ActivateCameraKeySwitchLFront();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter2");
        }
        else if (electricInt == 24)
        {
            virtualCamera.ActivateCameraKeySwitchLBack();
            AddToQueue("P06_ELECTRICITY_ExplanationKeySwitchAfter3");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 25)
        {
            OutlineManager.RemoveOutline(L_PlateTop);
            OutlineManager.RemoveOutline(L_PlateMid);
            OutlineManager.RemoveOutline(L_PlateBot);
            virtualCamera.ActivateCameraPowerToSwitchLeft();
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 1);
        }
        else if (electricInt == 26)
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
            AddToQueue("P06_ELECTRICITY_ExplanationBulb1");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb2");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb3");
        }
        else if (electricInt == 27)
        {
            virtualCamera.ActivateCameraPowerCableIn();
            AddToQueue("P06_ELECTRICITY_ExplanationBulb4");
        }
        else if (electricInt == 28)
        {
            AddToQueue("P06_ELECTRICITY_ExplanationBulb5");
            AddToQueue("P06_ELECTRICITY_ExplanationBulb6");
            KeyInputManagerScript.Instance.AllowElectricPath(electricChar-'A', 10);
        }
        else if (electricInt == 29)
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
            AddToQueue("P06_ELECTRICITY_Closing1");
            nextFunction = P06_ELECTRICITY_Closing;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.newDialogue = true;
            KeyInputManagerScript.Instance.pauseWire = false;
            enigmaMachine.EnableSingleKey('A', false, false);
            ObjectFadeManager.FadeInObject(RightWoodenWall, fadeDuration);
            ObjectFadeManager.FadeInObject(RightBlackWall, fadeDuration);
            ObjectFadeManager.FadeInObject(PlugBoardWall, fadeDuration);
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
    private void P07_MORSE_Opening()
    {
        print($"IN MORSE CODE {morseCode.finished}");
        if (!P07morseSetUpBool)
        {
            SoundEffectManagerScript.Instance.PlaySoundFXClip(SXDBKnoise, transform, 0.7f);
            P07morseSetUpBool = true;
        }
        if (dialogueManagerScript.clicked) morseCodeCanvas.SetActive(true);
        // TEMP
        if (morseCode.finished)
        {
            morseCodeCanvas.SetActive(false);
            print("STORY morse code Ending");
            morseCodeCanvas.SetActive(false);
            AddToQueue("P07_MORSE_Closing");
            encryptionText.SetActive(true);
            TextBoxManagerScript.Instance.SetCipherText(P08cipherText);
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
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_SetRotorUOM");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            // enigmaMachine.EnableBlackCover(false, true, true, false);
        }

        else if (P08DecryptOpeningInt == 2)
        {
            AddToQueue("P08_DECRYPT_Opening4");
            AddToQueue("P08_DECRYPT_Opening5");
            enigmaMachine.EnableBlackCover(false, true, false, false);
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
        }

        else if (P08DecryptOpeningInt == 3)
        {
            SetWindowPulse(true, true, false);
            if (virtualCamera.cameraRotorWindow.Priority < virtualCamera.cameraOverall.Priority) return;
            AddToQueue("P08_DECRYPT_Opening6");
            AddToQueue("P08_DECRYPT_Opening7");
            AddToQueue("P08_DECRYPT_Opening8");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
            SetWindowPulse(false);
        }
    
        else if (P08DecryptOpeningInt == 4)
        {
            // TEMP

//            enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 

            // if (!CorrectRotorPosition("III", "II", "I", 21, 15, 13)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, DECRYPT_COMBINATION_THIRD, DECRYPT_COMBINATION_SECON, DECRYPT_COMBINATION_FIRST)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false); 
            P08DecryptOpeningInt++;
        }




        // CHANGES HERE


        else if (P08DecryptOpeningInt == 5)
        {
            SetWindowPulse(true, false, false);
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            enigmaMachine.EnableBlackCover(false, true, true, false);
            enigmaMachine.EnableWoodenBox(false, true);
            enigmaMachine.EnablePlugState(true, true, true);
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraOverall.Priority) return;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_PlugBoard");
            AddToQueue("P08_DECRYPT_SetPlugBoard1");
            AddToQueue("P08_DECRYPT_SetPlugBoard2");
            virtualCamera.ActivateCameraPlugBoard();
            P08DecryptOpeningInt++;
            SetWindowPulse(false);
        }

        else if (P08DecryptOpeningInt == 6)
        {
            if (PlugboardSetProperly('G', 'O'))
            {
                GameManagerScript.Instance.LockPlugBoardObjectDictionary('G', 'O', true);
                enigmaMachine.EnablePlugState(true, true, true);
            }
            if (PlugboardSetProperly('T', 'W'))
            {
                GameManagerScript.Instance.LockPlugBoardObjectDictionary('T', 'W', true);
                enigmaMachine.EnablePlugState(true, true, true);    
            }

            if (PlugboardSetProperly('G', 'O') && PlugboardSetProperly('T', 'W'))
            {
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_TypeLetterYZV");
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

        else if (P08DecryptOpeningInt == 7)
        {
            virtualCamera.ActivateCameraKeyBoard();
            AddToQueue("P08_DECRYPT_DecipherRotorSettings5");
            AddToQueue("P08_DECRYPT_DecipherRotorSettings6");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;

        }
        
        else if (P08DecryptOpeningInt == 8)
        {
            enigmaMachine.EnableSingleKey('Y', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                AddToPlainText('M', false);
            }
        }
        else if (P08DecryptOpeningInt == 9)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('Y', false, false);
                P08DecryptOpeningInt++;
            }
        }

        else if (P08DecryptOpeningInt == 10)
        {
            AddToQueue("P08_DECRYPT_DecipherRotorSettings7");
            AddToQueue("P08_DECRYPT_DecipherRotorSettings8");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P08DecryptOpeningInt == 11)
        {
            enigmaMachine.EnableSingleKey('Z', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                AddToPlainText('A', false);
            }
        }
        else if (P08DecryptOpeningInt == 12)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('Z', false, false);
                P08DecryptOpeningInt++;
            }
        }
        else if (P08DecryptOpeningInt == 13)
        {
            enigmaMachine.EnableSingleKey('V', true, false);
            if(!KeyInputManagerScript.Instance.noKeyPressed)
            {
                P08DecryptOpeningInt++;
                AddToPlainText('N', false);
            }
        }
        else if (P08DecryptOpeningInt == 14)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed)
            {
                enigmaMachine.EnableSingleKey('V', false, false);
                P08DecryptOpeningInt++;
            }
        }

        else if (P08DecryptOpeningInt == 15)
        {
            AddToQueue("P08_DECRYPT_DecipherRotorSettings9");
            AddToQueue("P08_DECRYPT_DecipherRotorSettings10");
            AddToQueue("P08_DECRYPT_DecipherRotorSettings11");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            dialogueManagerScript.cutInDialogue = true;
        }

        else if (P08DecryptOpeningInt == 16)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_SetRotorMAN");
            // AddToQueue("P08_DECRYPT_DecipherRotorSettings4");
            P08DecryptOpeningInt++;
            dialogueManagerScript.clicked = false;
            // dialogueManagerScript.cutInDialogue = true;
            enigmaMachine.EnableBlackCover(false, true, false, false);
        }

        else if (P08DecryptOpeningInt == 17)
        {
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraOverall.Priority) 
            {
                enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            }
            else
            {
                enigmaMachine.EnableRotors(false, false, false, false, false, false);
                SetWindowPulse(true, true, false);
            }

            // if (!CorrectRotorPosition("III", "II", "I", 13, 1, 14)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, DECRYPT_COMBINATION_THIRD_TRUE, DECRYPT_COMBINATION_SECON_TRUE, DECRYPT_COMBINATION_FIRST_TRUE)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            enigmaMachine.EnableBlackCover(false, true, true, false);
            rotorLPositionMOVING = GameManagerScript.Instance.ReturnRotor(3).GetComponent<RotorScript>().rotorValue;
            rotorMPositionMOVING = GameManagerScript.Instance.ReturnRotor(2).GetComponent<RotorScript>().rotorValue;
            rotorRPositionMOVING = GameManagerScript.Instance.ReturnRotor(1).GetComponent<RotorScript>().rotorValue;
            P08DecryptOpeningInt++;
        }
        else if (P08DecryptOpeningInt == 18)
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
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_TypeMessage");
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
    private string FinishedMessage = "UOM MAN Allies Nearing Base";


    private void P08_DECRYPT_DecryptText()
    {
        if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraKeyBoard.Priority)
        {
            enigmaMachine.EnableBlackCover(false, true, false, false);
            if (P08wrongKeyPress)
            {
                enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false);
            }
        }
        else
        {
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
        }

        dialogueManagerScript.clicked = false;

        if (P08wrongKeyPress)
        {
            // enigmaMachine.EnableKey(false, false, false, true);
            SetWindowPulse(true, true, false);
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            P08wrongKeyPress = false;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_TypeMessage");
            SetWindowPulse(true, false, true);
            return;
        }
        else
        {   
            enigmaMachine.EnableKey(true, true, true, false);
            if (virtualCamera.cameraRotorWindow.Priority <= virtualCamera.cameraKeyBoard.Priority) enigmaMachine.EnableBlackCover(false, false, false, false);
            SetWindowPulse(true, false, true);
        }

        if (P08finished)
        {
            AddToQueue("P08_DECRYPT_Closing1");
            AddToQueue("P08_DECRYPT_Closing2");
            AddToQueue("P08_DECRYPT_Closing3");
            nextFunction = P08_DECRYPT_Closing;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            MeldeblockUIScript.Instance.Hide();
            return;
        } 

        
        if (KeyInputManagerScript.Instance.keyHeldDownList.Count == 0 && P08keyHeldDown) 
        {
            if (P08correct)
            {
                dialogueTextScript.HideDialogueBox();
                // Need to change here to get plain text
                // char newPlainChar = (char)(GameManagerScript.Instance.FindEncryptedText(P08currentCipherLetter.ToString())+'A');
                AddToPlainText(P08currentCipherLetter);
                P08cipherTextIndex++;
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
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P08_DECRYPT_HEADER_SetRotor", "P08_DECRYPT_BODY_WrongLetter");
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

    private int P08alliesMessageInt = 1;
    private void P08_DECRYPT_AlliesMessage()
    {
        enigmaMachine.EnableKey(false, false, false, false);
        if (!dialogueManagerScript.clicked) return;
        if (P08alliesMessageInt == 1)
        {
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
            nextFunction = P08_DECRYPT_DecryptText;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            return;
        }
        dialogueManagerScript.clicked = false;
        dialogueManagerScript.cutInDialogue = true;
        P08nearingMessageInt++;

    }
 
    private void AddToPlainText(Char newCipherChar, bool decode=true)
    {
        if ((TextBoxManagerScript.Instance.plainText.Length - 7) % 6 == 0)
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

    private void AddToCipherText(Char newPlainChar, bool decode=true)
    {
        if ((TextBoxManagerScript.Instance.cipherText.Length - 7) % 6 == 0)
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
        if (dialogueManagerScript.clicked)
        {
            AddToQueue("P08_DECRYPT_Closing4");
            print("IN P08_DECRYPT_CLOSING IF STATEMENT [][]");
            nextFunction = P09_BROKEN_SettingRotor;
            dialogueManagerScript.newDialogue = true;
            dialogueManagerScript.clicked = false;
            TextBoxManagerScript.Instance.HideText();
        }
        print("IN P08_DECRYPT_CLOSING [][]");
    }


    private int P09_BROKEN_SettingRotorInt = 0;
    private bool P09keyAlreadyPressed = false;
    private void P09_BROKEN_SettingRotor()
    {

        // TEMP for allowing box to open and close

        print($"IN P09_BROKEN_SettingRotor [][] {P09_BROKEN_SettingRotorInt}");

        if (!dialogueManagerScript.clicked) return;

        print($"IN P09_BROKEN_SettingRotor CLICKED [][] {P09_BROKEN_SettingRotorInt}");


        if (P09_BROKEN_SettingRotorInt == 0)
        {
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
            TextBoxManagerScript.Instance.AddColourCipherText("TOO ");
            TextBoxManagerScript.Instance.IncrementColourPlainText(4);
        }

        else if (P09_BROKEN_SettingRotorInt == 1)
        {
            SetWindowPulse(true, true, false);
            if (virtualCamera.cameraRotorWindow.Priority <= virtualCamera.cameraOverall.Priority) return;
            enigmaMachine.EnableBlackCover(false, false, false, false);
        }

        else if (P09_BROKEN_SettingRotorInt == 2)
        {
            // TEMP for making 123 rotors interactable
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 

            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            AddToQueue("P09_BROKEN_RotorSetting2");
            enigmaMachine.EnableSingleKey('T', true, false);
            dialogueManagerScript.cutInDialogue = true;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_TypeLetterTIL");
            SetWindowPulse(true, false, true);
        }
        // IF for pressing T
        else if (P09_BROKEN_SettingRotorInt == 3)
        {
            if (KeyInputManagerScript.Instance.noKeyPressed) return;
            P09keyAlreadyPressed = true;
            AddToCipherText('T');
            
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
            AddToCipherText('I');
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
            AddToCipherText('L');
            rotorLPositionMOVING = ENCRYPT_COMBINATION_THIRD_TIL;
            rotorMPositionMOVING = ENCRYPT_COMBINATION_SECON_TIL;
            rotorRPositionMOVING = ENCRYPT_COMBINATION_FIRST_TIL;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_SetRotorTIL");
        }
        else if (P09_BROKEN_SettingRotorInt == 6)
        {
            // TEMP changing rotor enables
            // enigmaMachine.EnableRotors(rotorRWrong, rotorMWrong, rotorLWrong, false, false, false); 
            SetWindowPulse(true, true, false);
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            AddToQueue("P09_BROKEN_RotorSetting4");
            enigmaMachine.EnableSingleKey('T', true, false);
            dialogueManagerScript.cutInDialogue = true;
            enigmaMachine.EnableKey(true, true, true, false);
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_EncryptMessage");
            // TextBoxManagerScript.Instance.SetPlainText("TOO TIL THIRD XPLAT OONXR ETREA TINGX");
            TextBoxManagerScript.Instance.SetPlainText("TOO TIL 3RD Platoon Retreating.");
            TextBoxManagerScript.Instance.IncrementColourPlainText(7);
            SetWindowPulse(true, false, true);
            // TextBoxManagerScript.Instance.AddColourCipherText("TOO ");
        }
        else if (P09_BROKEN_SettingRotorInt == 7)
        {
            if(KeyInputManagerScript.Instance.noKeyPressed) return;
            enigmaMachine.EnableKey(false, false, false, false);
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
            TextBoxManagerScript.Instance.SetPlainText("TOO TIL THIRD XPLAT OONXR ETREA TINGX");
            TextBoxManagerScript.Instance.IncrementColourPlainText(7);
            SetWindowPulse(true, true, false);
            enigmaMachine.EnableRotors(rotorMWrong, false, rotorLWrong, false, rotorRWrong, false); 
            // if (!CorrectRotorPosition("III", "II", "I", rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
            enigmaMachine.EnableRotors(false, false, false, false, false, false);
            AddToQueue("P09_BROKEN_Misspelling4");
            nextFunction = P09_BROKEN_FixLightBulb;
            dialogueManagerScript.newDialogue = true;
            SetWindowPulse(true, true, false);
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
    private bool lampboardPulsingSet = false;
    public GameObject lampboard;
    public GameObject P09bulbsTop;
    public GameObject P09bulbsMid;
    public GameObject P09bulbsBot;
    public GameObject lampTestingHole;
    public GameObject bin;
    public GameObject spareBulb;
    
    private void P09_BROKEN_FixLightBulb()
    {
        if (P09_BROKEN_FixLightBulbInt == 1)
        {
            // TEMP battery make true and make wooden box moveable
            // enigmaMachine.EnableWoodenBox(true, false);
            enigmaMachine.EnableBlackCover(false, true, false, false);
            // enigmaMachine.EnableKey(true, true, true, true);
            enigmaMachine.UpdateAllKeysHoldDown(true);
            KeyInputManagerScript.Instance.breakNextBulb = true;
        }
        else if (P09_BROKEN_FixLightBulbInt == 2)
        {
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
                OutlineManager.PulseOutline(lampboard, highlightColour);
                lampboardPulsingSet = true;
            }
            if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
            OutlineManager.RemoveOutline(lampboard);
            OutlineManager.PulseOutline(P09bulbsTop, highlightColour);
            OutlineManager.PulseOutline(P09bulbsMid, highlightColour);
            OutlineManager.PulseOutline(P09bulbsBot, highlightColour);
            AddToQueue("P09_BROKEN_BrokenBulb5");
            OutlineManager.PulseOutline(lampTestingHole, highlightColour);
        }

        else if (P09_BROKEN_FixLightBulbInt == 4)
        {
            AddToQueue("P09_BROKEN_BrokenBulb6");
            AddToQueue("P09_BROKEN_BrokenBulb7");
            dialogueManagerScript.cutInDialogue = true;
            OutlineManager.PulseOutline(lampTestingHole, highlightColour);
        }

        else if (P09_BROKEN_FixLightBulbInt == 5)
        {
            AddToQueue("P09_BROKEN_BrokenBulb8");
            virtualCamera.ActivateCameraLampBoard();
            OutlineManager.PulseOutline(bin, highlightColour);
            dialogueManagerScript.cutInDialogue = true;
        }



        // CHange here


        else if (P09_BROKEN_FixLightBulbInt == 6) {
            OutlineManager.RemoveOutline(lampTestingHole);
            OutlineManager.PulseOutline(spareBulb, highlightColour);
            AddToQueue("P09_BROKEN_BrokenBulb9");
            AddToQueue("P09_BROKEN_BrokenBulb10");
            dialogueManagerScript.cutInDialogue = true;
        }
        else if (P09_BROKEN_FixLightBulbInt == 7) {
            AddToQueue("P09_BROKEN_BrokenBulb11");
            OutlineManager.RemoveOutline(bin);
            OutlineManager.RemoveOutline(spareBulb);
            enigmaMachine.EnableBlackCover(true, true, false, false);
            enigmaMachine.EnableKey(true, true, true, true);
            enigmaMachine.EnableBulb(true, true, true, false);
            enigmaMachine.EnableSpareBulb(true);
            enigmaMachine.EnableBin(true);
            dialogueManagerScript.cutInDialogue = true;
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P09_BROKEN_HEADER_SetRotor", "P09_BROKEN_BODY_ReplaceBulb");
        }
        else if (P09_BROKEN_FixLightBulbInt == 8)
        {
            if (virtualCamera.cameraRotorWindow.Priority > virtualCamera.cameraOverall.Priority) enigmaMachine.EnableBlackCover(false, true, false, false);
            else enigmaMachine.EnableBlackCover(true, true, false, false);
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
            LampTestingScript.Instance.numberOfTries = 0;
            nextFunction = P10_ENCRYPT_EncryptingWordSetUp;
            dialogueManagerScript.newDialogue = true;
        }
        P09_BROKEN_FixLightBulbInt++;
        dialogueManagerScript.clicked = false;
    }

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
        // TextBoxManagerScript.Instance.SetPlainText("TOO TIL THIRD XPLAT OONXR ETREA TINGX");
        // TextBoxManagerScript.Instance.AddColourCipherText("TOO ");
        // plainTextBox.text = "TOO TIL THIRD XPLAT OONXR ETREA TINGX";
        // cipherTextBox.text = "TOO XXX "; 
        if (!dialogueManagerScript.clicked) return;
        encryptionText.SetActive(true);

        // TEMP to interact with keys and power
        enigmaMachine.EnableKey(true, true, true, true);
        // enigmaMachine.EnableBlackCover(false, true, true, false);
        enigmaMachine.EnableBlackCover(true, false, false, false);
        AddToQueue("P10_ENCRYPT_Encrypting1");
        AddToQueue("P10_ENCRYPT_Encrypting2");
        dialogueManagerScript.cutInDialogue = true;
        dialogueManagerScript.clicked = false;
        MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_EncryptMessage");

        currentFunction = P10_ENCRYPT_EncryptingWord;
        P10_ENCRYPT_EncryptingWord();
    }

    private bool P10holdDownKey = false;
    private void P10_ENCRYPT_EncryptingWord()
    {
        if (AnimationHandlerScript.Instance.ReturnBlackCoverFlapState()) return;
        else enigmaMachine.EnableBlackCover(false, true, false, false);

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
                if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
                print("EXITED ROTOR FIXING");
                enigmaMachine.EnableRotors(false, false, false, false, false, false);
                if (P10holdDownKey) enigmaMachine.UpdateAllKeysHoldDown(true);
                else enigmaMachine.EnableKey(true, true, true, true);
                P10WrongKeyPress = false;
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_EncryptMessage");
            }
            
            return;
        }
        
        if (P10KeyPress && !P10holdDownKey) return;

        if ((char)(KeyInputManagerScript.Instance.keyHeldDownList[0] + 'A') == P10plainText[P10currentIndex])
        {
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
                // dialogueManagerScript.clicked = false;
                return;
            }
            dialogueTextScript.HideDialogueBox();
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
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P11_EVACUATE_HEADER_Evacuate", "P11_EVACUATE_BODY_Evacuate");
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
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_WrongLetter");

        }
        print($"{KeyInputManagerScript.Instance.keyHeldDownList[0]} AND {P10plainText[P10currentIndex]}");

    }

    private bool P10setDialogue = false; 
    private bool P10wrongMethod = false;
    private int P10wrongMethodInt = 1;
    private char P10brokenBulbChar;
    private bool P10MeldeFlag = false;
    private void P10_ENCRYPT_BrokenBulb()
    {
        if (!P10MeldeFlag)
        {
            MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_ReplaceBulb");
            P10MeldeFlag = true;
        }
        // teaching how to do the proper method
        if (P10wrongMethod)
        {
            print($"ZXCVB {P10wrongMethod}");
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
                if (!CorrectRotorPosition(SET_COMBINATION_THIRD, SET_COMBINATION_SECON, SET_COMBINATION_FIRST, rotorLPositionMOVING, rotorMPositionMOVING, rotorRPositionMOVING)) return;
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
                MeldeblockUIScript.Instance.HideAndShowNewMessage("P10_ENCRYPT_HEADER_ReplaceBulb", "P10_ENCRYPT_BODY_RollRotorBack");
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

        if (!evacuatePressed) return;
        evacuatePressed = false;
        print("GETTING ROTOR SHUFFLING");
        rotorShuffled = RotorSwappingControllerScript.Instance.rotorShuffled;
        print($"AFTER GETTING ROTOR SHUFFLING: {RotorSwappingControllerScript.Instance.rotorShuffled} AND {rotorShuffled}");
        plugBoardUnplugged = GameManagerScript.Instance.PlugBoardUnplugged();

        if (!rotorShuffled || !plugBoardUnplugged || GameManagerScript.Instance.powerOn)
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