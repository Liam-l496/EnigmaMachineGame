using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ExtraDetailScript : MonoBehaviour
{

    public static ExtraDetailScript Instance;
    [SerializeField] private VirtualCameraScript virtualCamera;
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

    public string CurrentInteracting; 
    public GameObject CurrentInteractingObject;


    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void InteractingWithClickable(string newInteractingString, GameObject newInteractingObject)
    {
        BackButtonPressed();
        CurrentInteracting = newInteractingString;
        CurrentInteractingObject = newInteractingObject;
        pauseButton.SetActive(false);
        backButton.SetActive(true);
        AnimationHandlerScript.Instance.ExtraDetail = true;
        EnigmaMachineInteractableControllerScript.Instance.DisableAllInteractable();
        if (CurrentInteractingObject) CurrentInteractingObject.GetComponent<BoxCollider>().enabled = false;
        ShowDescriptionScript.Instance.DisplayDescription(CurrentInteracting);
    }

    public void BackButtonPressed()
    {
        CurrentInteracting = null;
        ShowDescriptionScript.Instance.ClearCurrentBoxes();
        ReturnToOverallCamera();
        DefaultButtonLayout();
        AnimationHandlerScript.Instance.ExtraDetail = false;
        EnigmaMachineInteractableControllerScript.Instance.EnableAllInteractable();
        if (CurrentInteractingObject) CurrentInteractingObject.GetComponent<BoxCollider>().enabled = true;
        CurrentInteractingObject = null;
    }

    private void ReturnToOverallCamera()
    {
        virtualCamera.ActivateCameraOverall();
    }

    private void DefaultButtonLayout()
    {
        pauseButton.SetActive(true);
        backButton.SetActive(false);
    }



    public void DeactivateInteractable(GameObject gameObject)
    {
        if (gameObject == CurrentInteractingObject)
        {
            BackButtonPressed();
        }
        if (gameObject) gameObject.GetComponent<BoxCollider>().enabled = false;
    }

    public void ActivateInteractable(GameObject gameObject)
    {
        gameObject.GetComponent<BoxCollider>().enabled = true;
    }

    public void UpdateObjectState(bool activate, GameObject gameObject)
    {
        if (activate)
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
    }

    public void ActivateEverything()
    {
        UpdatePowerInteractable(true);
        UpdateExtraBulb(true);
        UpdateGreenGlass(true);
        UpdateInstruction(true);
        UpdateExtraPlug(true);
    }

    public void UpdateLidState(bool activate)
    {
        UpdateExtraBulb(activate);
        UpdateGreenGlass(activate);
        UpdateInstruction(activate);
        UpdateExtraPlug(activate);
    }


    public void ClickedPowerInteractable()
    {
        InteractingWithClickable("PowerInteractable", PowerInteractable);
        virtualCamera.ActivateCameraPowerInteractable();
        EnigmaMachineInteractableControllerScript.Instance.EnableBlackCover(false, false, true, false);
    }

    public void UpdatePowerInteractable(bool activate)
    {
        UpdateObjectState(activate, PowerInteractable);
    }

    public void ClickedExtraBulb()
    {
        InteractingWithClickable("ExtraBulb", ExtraBulbInteractable);
        virtualCamera.ActivateCameraExtraBulbInteractable();
    }

    public void UpdateExtraBulb(bool activate)
    {
        UpdateObjectState(activate, ExtraBulbInteractable);
    }

    public void ClickedGreenGlass()
    {
        InteractingWithClickable("GreenGlass", GreenGlassInteractable);
        virtualCamera.ActivateCameraGreenGlassInteractable();
    }

    public void UpdateGreenGlass(bool activate)
    {
        UpdateObjectState(activate, GreenGlassInteractable);
    }

    public void ClickedInstruction()
    {
        InteractingWithClickable("Instruction", InstructionInteractable);
        virtualCamera.ActivateCameraInstructionInteractable();
    }

    public void UpdateInstruction(bool activate)
    {
        UpdateObjectState(activate, InstructionInteractable);
    }

    public void ClickedExtraPlug()
    {
        InteractingWithClickable("ExtraPlug", ExtraPlugInteractable);
        virtualCamera.ActivateCameraExtraPlugInteractable();
    }

    public void UpdateExtraPlug(bool activate)
    {
        UpdateObjectState(activate, ExtraPlugInteractable);
    }
}
