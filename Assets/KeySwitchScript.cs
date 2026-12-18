using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;

public class KeySwitchScript : MonoBehaviour
{

    [SerializeField] private CinemachineVirtualCamera keySwitchCamera;
    private BoxCollider boxCollider;
    private VirtualCameraScript virtualCamera;
    private Interactable interactable;
    private bool storyModeActive = false;

    void Start()
    {
        virtualCamera = VirtualCameraScript.Instance;
        boxCollider = GetComponent<BoxCollider>();
        interactable = GetComponent<Interactable>();

    }

    public void ClickOnKeySwitch()
    {
        ExtraDetailScript.Instance.ClickedKeySwitch(interactable.interactableName, gameObject);
        virtualCamera.ActivateCameraExternal(keySwitchCamera);
        EnigmaMachineInteractableControllerScript.Instance.EnableKey(true, true, true, false);
    }

    public void ChangeColliderState(bool newState)
    {
        boxCollider.enabled = newState;
    }

    private void OnEnable()
    {
        DialogueManagerScript.StoryModeActive += StoryModeActive;
    }

    private void OnDisable()
    {
        DialogueManagerScript.StoryModeActive -= StoryModeActive;
    }

    private void StoryModeActive(bool newState)
    {
        storyModeActive = newState;
        if (storyModeActive)
        {
            ChangeColliderState(false);
        }
        else
        {
            ChangeColliderState(true);
        }
    }


}
