using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class PauseMenuScript : MonoBehaviour
{

    public static PauseMenuScript Instance;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject stopInteractionBlock;
    [SerializeField] private ExtraDetailScript extraDetail;
    [SerializeField] private ShowDescriptionScript showDescription;
    [SerializeField] private AnimationHandlerScript animationHander;

    [Header("Score Text")]
    [SerializeField] private TMP_Text scoreText;


    [Header("Score Dictionary")]
    private Dictionary<String, int> objectMax;
    private Dictionary<String, List<int>> objectCounter;


    public bool paused = false;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        pauseMenu.SetActive(false);
    }


    public void ClickedPauseButton()
    {
        ActivatePauseMenu(true);   
        UpdateScoreText();
        Time.timeScale = 0f;
    }
    
    public void ClickedResumeButton()
    {
        ActivatePauseMenu(false);
        Time.timeScale = 1f;
    }

    public void ClickedMainMenuButton()
    {
        ActivatePauseMenu(false);
        Time.timeScale = 1f;
        CheckRotorState();
        CheckBatteryLid();
        CheckBlackFlap();
        CheckPlugBoard();
        CheckWindow();
        Invoke(nameof(CheckWoodenLid), 0.2f);
        EnigmaMachineInteractableControllerScript.Instance.DisableAllInteractable();
        EnigmaMachineInteractableControllerScript.Instance.EnableWoodenBox(true, false);
        VirtualCameraScript.Instance.ActivateCameraStarting();
    }

    /////////////////////////////////////////////////////////  
    private void CheckRotorState()
    {
        if (animationHander.ReturnReflectorState()) return;

        animationHander.UpdateReflectorState();
    }

    private void CheckBatteryLid()
    {
        if (!animationHander.ReturnBatteryBox()) return;
    
        animationHander.UpdateBatteryBoxState();
    }

    private void CheckBlackFlap()
    {
        if (!animationHander.ReturnBlackCoverFlapState()) return;

        animationHander.UpdateBlackCoverFlapState();
    }

    private void CheckPlugBoard()
    {
        if (!animationHander.ReturnPlugBoardState()) return;

        animationHander.UpdatePlugBoardState();
    }

    private void CheckWindow()
    {
        if (!animationHander.ReturnWindowState()) return;

        animationHander.UpdateWindowFlapState();
    }

    private void CheckWoodenLid()
    {
        if (!animationHander.ReturnWoodenLidState()) return;

        animationHander.UpdateWoodenLidState();
    }



    /////////////////////////////////////////////////////////




    private void ActivatePauseMenu(bool activate)
    {
        pauseMenu.SetActive(activate);
        stopInteractionBlock.SetActive(activate);   
        paused = activate;
    }

    private void UpdateScoreText()
    {
        objectMax = showDescription.GetObjectCounterMax();
        objectCounter = showDescription.GetObjectDescriptionCounter();
        string finalString = "Found Object\n";
        foreach (string objectName in objectMax.Keys)
        {
            finalString += FormatScoreText(objectName);
        }
        scoreText.text = finalString;

    }

    private string FormatScoreText(string objectName)
    {
        string returnString = "";
        returnString += objectName + ": " + (objectCounter[objectName]).Count + " / " + objectMax[objectName] + "\n";
        return returnString;
    }

    


}
