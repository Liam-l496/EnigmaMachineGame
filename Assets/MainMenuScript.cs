using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuScript : MonoBehaviour
{
    
    [Header("Controllers")]
    public GameObject MainMenuUI;
    public EnigmaMachineInteractableControllerScript enigmaMachine;
    public AnimationHandlerScript animationHandler;
    
    [Header("Story Mode")]
    public GameObject storyModeObject;
    public GameObject storyModeUI;
    

    void Start()
    {
        ActivateMainMenu();
        animationHandler.mainMenu = true;
    }

    void Update()
    {
        if (animationHandler.ReturnWoodenLidState() && MainMenuUI.activeSelf)
        {
            DeactivateMainMenu();
        }
        else if (!animationHandler.ReturnWoodenLidState() && !MainMenuUI.activeSelf)
        {
            ActivateMainMenu();
        }
    }
    
    private void ActivateMainMenu()
    {
        print("ACTIVATING MAIN MENU");
        MainMenuUI.SetActive(true);
        enigmaMachine.DisableAllInteractable();
        print("1ENABLING WOODEN BOX");
        enigmaMachine.EnableWoodenBox(true, false);
        print("2ENABLING WOODEN BOX");
    
    }

    private void DeactivateMainMenu()
    {
        MainMenuUI.SetActive(false);
        enigmaMachine.EnableAllInteractable();
        print("DEACTIVATING MAIN MENU");
        animationHandler.mainMenu = false;
        // enigmaMachine.DisableAllInteractable();
        // enigmaMachine.EnableWoodenBox(true, false);
    }

    public void StartGame()
    {
        storyModeObject.SetActive(true);
        storyModeUI.SetActive(true);
        DeactivateMainMenu();
        animationHandler.storyMode = true;
        animationHandler.UpdateWoodenLidState();
    }

    public void PlayAround()
    {
        DeactivateMainMenu();
    }



}
