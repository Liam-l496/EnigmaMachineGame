using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;
using UnityEngine.UI;

public class ExtraDetailScript : MonoBehaviour
{

    public static ExtraDetailScript Instance;
    [Header("External Script")] 
    [SerializeField] private VirtualCameraScript virtualCamera;
    [SerializeField] private SceneDeclutterAnimator declutterAnimator;

    [Header("Buttons")]
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject backButton;
    [SerializeField] private GameObject respawnKeySheetButton;

    [Header("Power Interactable")]
    [SerializeField] private GameObject PowerInteractable;

    [Header("Wooden Lid")]
    [SerializeField] private GameObject ExtraBulbInteractable;
    [SerializeField] private GameObject GreenGlassInteractable;
    [SerializeField] private GameObject InstructionInteractable;
    [SerializeField] private GameObject ExtraPlugInteractable;

    [Header("Back Wall")]
    [SerializeField] private GameObject BackWall;
    [SerializeField] private GameObject BackWallBlack;
    [SerializeField] private GameObject ClickKeyToggle;
    private bool ClickedKey = false; 

    [Header("Reflector")]
    [SerializeField] private GameObject Reflector;
    [SerializeField] private List<Transform> RotorToLift;

    [Header("Inside Lighting")]
    [SerializeField] private GameObject InsideLightObject;

    [Header("Story Mode Active")]
    private bool storyModeActive = false;

    public string CurrentInteracting; 
    public GameObject CurrentInteractingObject;
    private bool declutterInAnimation = false;


    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        InsideLightObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (storyModeActive) return;
        CheckInsideLight();
        UpdateDeclutterController();
    }

    private bool InteractingWithClickable(string newInteractingString, GameObject newInteractingObject)
    {
        if (storyModeActive) return false;

        BackButtonPressed();
        CurrentInteracting = newInteractingString;
        CurrentInteractingObject = newInteractingObject;
        pauseButton.SetActive(false);
        backButton.SetActive(true);
        AnimationHandlerScript.Instance.ExtraDetail = true;
        EnigmaMachineInteractableControllerScript.Instance.DisableAllInteractable();
        UpdateCollider(CurrentInteractingObject, false);
        // if (CurrentInteractingObject) CurrentInteractingObject.GetComponent<BoxCollider>().enabled = false;
        ShowDescriptionScript.Instance.DisplayDescription(CurrentInteracting);
        RunUniqueInteract();

        return true;
    }

    public void BackButtonPressed()
    {
        ReturnToOverallCamera();
        DefaultButtonLayout();
        RunUniqueBackButton();
        CurrentInteracting = null;
        ShowDescriptionScript.Instance.ClearCurrentBoxes();
        AnimationHandlerScript.Instance.ExtraDetail = false;

        if (storyModeActive)
        {
            EnigmaMachineInteractableControllerScript.Instance.DisableAllInteractable();
            UpdateCollider(CurrentInteractingObject, false);
        }
        else
        {
            EnigmaMachineInteractableControllerScript.Instance.EnableAllInteractable();
            UpdateCollider(CurrentInteractingObject, true);
        }

        // if (CurrentInteractingObject) CurrentInteractingObject.GetComponent<BoxCollider>().enabled = true;
        CurrentInteractingObject = null;
    }

    private void UpdateCollider(GameObject interactingObject, bool colliderEnabled)
    {
        if (!interactingObject) return;
        if (interactingObject.TryGetComponent<Collider>(out Collider col))
        {
            col.enabled = colliderEnabled;
            print($"{interactingObject.name} + Collider + {colliderEnabled}");
        }
    }

    private void ReturnToOverallCamera()
    {
        if (CurrentlyOnKeySwitch())
        {
            virtualCamera.ActivateCameraPowerToSwitchLeft();
            // InsideLightObject.SetActive(false);
        }
        else if (CurrentInteracting == "BackWall")
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
        }
        else if (CurrentInteracting == "Reflector")
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
        }
        else
        {
            virtualCamera.ActivateCameraOverall();
        }
    }

    private void DefaultButtonLayout()
    {
        pauseButton.SetActive(true);
        backButton.SetActive(false);
    }

    private void RunUniqueInteract()
    {
        if (CurrentInteracting == "BackWall")
        {
            UpdateCollider(CurrentInteractingObject, true);
        }
    }

    private void RunUniqueBackButton()
    {
        if (CurrentInteracting == "BackWall")
        {
            FadeBackWall(false);
            virtualCamera.ActivateCameraRatchetAndPawlLight(false);
            // ClickKeyToggle.SetActive(false);
            if (ClickedKey)
            {
                ClickKeyToggle.GetComponent<Toggle>().isOn = true;
                // ToggleKey();
            }
            ClickKeyToggle.SetActive(false);
        }
        else if (CurrentInteracting == "Reflector")
        {
            declutterAnimator.AnimateDown(RotorToLift);
        }
        // CheckInsideLight();
    }


    public void DeactivateInteractable(GameObject gameObject)
    {
        if (gameObject == CurrentInteractingObject)
        {
            BackButtonPressed();
        }
        // if (gameObject) gameObject.GetComponent<BoxCollider>().enabled = false;
        UpdateCollider(gameObject, false);
        print("+ FINISHED UPDATING COLLIDER");
    }

    public void ActivateInteractable(GameObject gameObject)
    {
        if (storyModeActive)
        {
            DeactivateInteractable(gameObject);
            return;
        }
        // gameObject.GetComponent<BoxCollider>().enabled = true;
        UpdateCollider(gameObject, true);
    }

    public void UpdateObjectState(bool activate, GameObject gameObject)
    {
        if (activate && !storyModeActive)
        {
            ActivateInteractable(gameObject);
        }
        else
        {
            DeactivateInteractable(gameObject);
        }
    }

    public void DeactivateEverything()
    {
        UpdatePowerInteractable(false);
        UpdateExtraBulb(false);
        UpdateGreenGlass(false);
        UpdateInstruction(false);
        UpdateExtraPlug(false);
        UpdateBackWall(false);
        UpdateReflector(false);
    }

    public void ActivateEverything()
    {
        UpdatePowerInteractable(true);
        UpdateExtraBulb(true);
        UpdateGreenGlass(true);
        UpdateInstruction(true);
        UpdateExtraPlug(true);
        UpdateBackWall(false);
    }

    public void UpdateLidState(bool activate)
    {
        print("+ CHANIGNNG LID STATE");
        UpdateExtraBulb(activate);
        UpdateGreenGlass(activate);
        UpdateInstruction(activate);
        UpdateExtraPlug(activate);
    }

    private void CheckInsideLight()
    {
        if (virtualCamera.cameraPowerToSwitchLeft.Priority > virtualCamera.cameraOverall.Priority || CurrentlyOnKeySwitch())
        {
            InsideLightObject.SetActive(true);
        }
        else
        {
            InsideLightObject.SetActive(false);
        }
    }

    private void UpdateDeclutterController()
    {
        if (declutterAnimator.CurrentlyInAnimation)
        {
            EnigmaMachineInteractableControllerScript.Instance.DisableAllInteractable();
            declutterInAnimation = true;
        }
        else if (declutterInAnimation && CurrentInteracting != "Reflector" && !storyModeActive)
        {
            EnigmaMachineInteractableControllerScript.Instance.EnableAllInteractable();
            declutterInAnimation = false;
        }
        else
        {
            declutterInAnimation = false;
        }
    }

    private bool CurrentlyOnKeySwitch()
    {
        return CurrentInteracting == "KeySwitchBottom" || CurrentInteracting == "KeySwitchMiddle" || CurrentInteracting == "KeySwitchTop";
    }


    public void ClickedPowerInteractable()
    {
        if (!InteractingWithClickable("PowerInteractable", PowerInteractable)) return;

        virtualCamera.ActivateCameraPowerInteractable();
        EnigmaMachineInteractableControllerScript.Instance.EnableBlackCover(false, false, true, false);
    }

    public void UpdatePowerInteractable(bool activate)
    {
        UpdateObjectState(activate, PowerInteractable);
    }

    public void ClickedExtraBulb()
    {
        if (!InteractingWithClickable("ExtraBulb", ExtraBulbInteractable)) return;

        virtualCamera.ActivateCameraExtraBulbInteractable();
    }

    public void UpdateExtraBulb(bool activate)
    {
        UpdateObjectState(activate, ExtraBulbInteractable);
    }

    public void ClickedGreenGlass()
    {
        if (!InteractingWithClickable("GreenGlass", GreenGlassInteractable)) return;

        virtualCamera.ActivateCameraGreenGlassInteractable();
    }

    public void UpdateGreenGlass(bool activate)
    {
        UpdateObjectState(activate, GreenGlassInteractable);
    }

    public void ClickedInstruction()
    {
        if (!InteractingWithClickable("Instruction", InstructionInteractable))
        {
            if (storyModeActive) virtualCamera.ActivateCameraInstructionInteractable();
            return; 
        }

        virtualCamera.ActivateCameraInstructionInteractable();
    }

    public void UpdateInstruction(bool activate)
    {
        UpdateObjectState(activate, InstructionInteractable);
    }

    public void ForceUpdateInstruction(bool activate)
    {
        if (activate)
        {
            UpdateCollider(InstructionInteractable, true);
        }
        else
        {
            DeactivateInteractable(InstructionInteractable);
        }
    }

    public void ClickedExtraPlug()
    {
        if (!InteractingWithClickable("ExtraPlug", ExtraPlugInteractable)) return;

        virtualCamera.ActivateCameraExtraPlugInteractable();
    }

    public void UpdateExtraPlug(bool activate)
    {
        UpdateObjectState(activate, ExtraPlugInteractable);
    }

    public void ClickedKeySwitch(string name, GameObject keySwitch)
    {
        if (!InteractingWithClickable(name, keySwitch)) return;
    }

    public void ClickedBackWall()
    {
        if (storyModeActive) return;
        if (CurrentInteracting == "BackWall") return;

        if (!InteractingWithClickable("BackWall", BackWall)) return;

        virtualCamera.ActivateCameraRatchetAndPawl();
        virtualCamera.ActivateCameraRatchetAndPawlLight(true);
        FadeBackWall(true);
        ClickedKey = false;
        ClickKeyToggle.SetActive(true);
    }

    public void UpdateBackWall(bool activate)
    {
        UpdateObjectState(activate, BackWall);
    }

    private void FadeBackWall(bool fadeOut)
    {
        BackWall.GetComponent<Outline>().enabled = false;
        if (fadeOut) {
            ObjectFadeManager.FadeObject(BackWall);
            ObjectFadeManager.FadeObject(BackWallBlack);
        }
        else
        {
            ObjectFadeManager.FadeInObject(BackWall);
            ObjectFadeManager.FadeInObject(BackWallBlack);
        }
        // BackWallBlack.GetComponent<Outline>().enabled = false;
    }

    public void ToggleKey()
    {
        if (storyModeActive) return;

        ClickedKey = !ClickedKey;
        if (ClickedKey)
        {
            KeyInputManagerScript.Instance.KeyPress("A");
        }
        else
        {
            KeyInputManagerScript.Instance.KeyRelease("A");
        }
    }

    public void ClickedReflector()
    {
        if (!InteractingWithClickable("Reflector", Reflector)) return;

        virtualCamera.ActivateCameraReflectorInteractable();
        declutterAnimator.AnimateUp(RotorToLift);
    }

    public void UpdateReflector(bool activate)
    {
        UpdateObjectState(activate, Reflector);
    }


    private void OnEnable()
    {
        DialogueManagerScript.StoryModeActive += UpdateClickableState;
    }

    private void OnDisable()
    {
        DialogueManagerScript.StoryModeActive -= UpdateClickableState;
    }

    private void UpdateClickableState(bool newState)
    {
        storyModeActive = newState;
        if (storyModeActive)
        {
            if (!string.IsNullOrEmpty(CurrentInteracting))
            {
                BackButtonPressed();
            }
            DeactivateEverything();
            EnigmaMachineInteractableControllerScript.Instance.DisableAllInteractable();
        }
        else
        {
            ActivateEverything();
            EnigmaMachineInteractableControllerScript.Instance.EnableAllInteractable();
        }
    }
}