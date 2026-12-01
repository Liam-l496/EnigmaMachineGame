using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Localization.Plugins.XLIFF.V12;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using System.Linq;
using System.Data.Common;

public class EnigmaMachineInteractableControllerScript : MonoBehaviour
{

    public static EnigmaMachineInteractableControllerScript Instance;

    [Header("Wooden Box")]
    public GameObject WoodenBoxLid;
    public GameObject WoodenBoxFlap;

    [Header("Black Cover")]
    public GameObject BlackCoverFlap;
    public GameObject RotorWindow;
    public GameObject PowerKnob;
    public GameObject PowerKnobInside;

    [Header("Rotor And Reflector")]
    public GameObject Rotor1;
    public GameObject Rotor2;
    public GameObject Rotor3;
    public GameObject Rotor4;
    public GameObject Rotor5;
    public GameObject Reflector;

    [Header("Inside Components")]
    public GameObject BatteryLid;

    [Header("Keys")]
    public GameObject KeysTop;
    public GameObject KeysMiddle;
    public GameObject KeysBottom;
    public GameObject KeyHolder;

    [Header("Bulb")]
    public GameObject BulbTop;
    public GameObject BulbMiddle;
    public GameObject BulbBottom;
    public GameObject LampBoard;

    [Header("Spare Bulb")] 
    public GameObject SpareBulbObject;

    [Header("Key Sheet")]
    public GameObject KeySheet;

    [Header("Bin")]
    public GameObject Bin;

    [Header("Plug Board Plug")]
    public PlugBoardPlugMasterScript plug1;
    public PlugBoardPlugMasterScript plug2;
    public PlugBoardPlugMasterScript plug3;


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



    public void DisableAllInteractable()
    {
        EnableWoodenBox(false, false);
        EnableBlackCover(false, false, false, false);
        EnableRotors(false, false, false, false, false, false);
        EnableInsideComponent(false);
        // Keys
        EnableKey(false, false, false, false);
        EnableBulb(false, false, false, false);
        EnableSpareBulb(false);
        EnableKeySheet(false);
        EnableBin(false);
        EnablePlugState(false, false, false);
    }

    public void UpdateObjectState(GameObject objectSelected, bool state)
    {
        if (!state)
        {
            objectSelected.GetComponent<Interactable>().isSelected = false;
        }
        objectSelected.GetComponent<Interactable>().enabled = state;
        objectSelected.GetComponent<BoxCollider>().enabled = state;
    }

    public void EnableWoodenBox(bool lid, bool flap)
    {
        UpdateObjectState(WoodenBoxLid, lid);
        UpdateObjectState(WoodenBoxFlap, flap);
    }

    public void EnableBlackCover(bool flap, bool window, bool knob, bool knobInside)
    {
        UpdateObjectState(BlackCoverFlap, flap);
        UpdateObjectState(RotorWindow, window);
        UpdateObjectState(PowerKnob, knob);
        UpdateObjectState(PowerKnobInside, knobInside);
    }

    public void EnableRotors(bool rotor1, bool rotor2, bool rotor3, bool rotor4, bool rotor5, bool reflector)
    {
        UpdateObjectState(Rotor1, rotor1);
        UpdateObjectState(Rotor2, rotor2);
        UpdateObjectState(Rotor3, rotor3);
        UpdateObjectState(Rotor4, rotor4);
        UpdateObjectState(Rotor5, rotor5);
        UpdateObjectState(Reflector, reflector);
    }

    public void EnableInsideComponent(bool batteryBox)
    {
        UpdateObjectState(BatteryLid, batteryBox);
    }



    /// <summary>
    /// Key Interactable
    /// </summary>
    public void EnableKey(bool top, bool middle, bool bottom, bool keyholder)
    {
        UpdateAllRowKey(KeysTop, top);
        UpdateAllRowKey(KeysMiddle, middle);
        UpdateAllRowKey(KeysBottom, bottom); 
        UpdateObjectState(KeyHolder, keyholder);
    }

    public void UpdateAllRowKey(GameObject rowObject, bool newState, bool enableLock=false)
    {
        foreach (Transform child in rowObject.transform)
        {
            // Find the specific grandchild inside this child by its exact name
            Transform grandchild = child.Find("Key");

            if (grandchild != null)
            {
                // Grab the component you want (replace Image with your component type)
                UpdateObjectState(grandchild.gameObject, newState);
                child.gameObject.GetComponent<KeyScript>().storyModeHeldDownLock = enableLock;
            }
        }
    }

    public void UpdateAllKeysHoldDown(bool state, bool holdDownState=true)
    {
        UpdateAllRowKey(KeysTop, state, holdDownState);
        UpdateAllRowKey(KeysMiddle, state, holdDownState);
        UpdateAllRowKey(KeysBottom, state, holdDownState); 
    }


    private char[] KeyRowTop = new char[] {'Q', 'W', 'E', 'R', 'T', 'Z', 'U', 'I', 'O'};
    private char[] KeyRowMid = new char[] {'A', 'S', 'D', 'F', 'G', 'H', 'J', 'K'};
    private char[] KeyRowBot = new char[] {'P', 'Y', 'X', 'C', 'V', 'B', 'N', 'M', 'L'};

    public void EnableSingleKey(char singleCharacter, bool state, bool EnableLock)
    {
        int index;
        if (KeyRowTop.Contains(singleCharacter))
        {
            index = Array.IndexOf(KeyRowTop, singleCharacter);
            FindAndEnableKey(KeysTop, index, state, EnableLock);
        }
        else if (KeyRowMid.Contains(singleCharacter))
        {
            index = Array.IndexOf(KeyRowMid, singleCharacter);
            print($"{KeysMiddle} {index} {EnableLock}");
            FindAndEnableKey(KeysMiddle, index, state, EnableLock);
        }
        else if (KeyRowBot.Contains(singleCharacter))
        {
            index = Array.IndexOf(KeyRowBot, singleCharacter);
            FindAndEnableKey(KeysBottom, index, state, EnableLock);
        }
        else return;
    }

    public void FindAndEnableKey(GameObject rowObject, int index, bool newState, bool enableLock)
    {
        int count = -1;
        foreach (Transform child in rowObject.transform)
        {
            count++;
            if (count != index) continue;
            // Find the specific grandchild inside this child by its exact name
            Transform grandchild = child.Find("Key");

            if (grandchild != null)
            {
                // Grab the component you want (replace Image with your component type)
                UpdateObjectState(grandchild.gameObject, newState);
                child.gameObject.GetComponent<KeyScript>().storyModeHeldDownLock = enableLock;
            }
        }
    }

    /// <summary>
    /// Bulb Interactable
    /// </summary>

    public void EnableBulb(bool top, bool middle, bool bottom, bool lampBoard)
    {
        UpdateAllRowBulb(BulbTop, top);
        UpdateAllRowBulb(BulbMiddle, middle);
        UpdateAllRowBulb(BulbBottom, bottom); 
        UpdateObjectState(LampBoard, lampBoard);
    }

    public void UpdateAllRowBulb(GameObject rowObject, bool newState)
    {
        foreach (Transform child in rowObject.transform)
        {
            // Find the specific grandchild inside this child by its exact name
            Transform grandchild = child.Find("Bulb");

            if (grandchild != null)
            {
                // Grab the component you want (replace Image with your component type)
                UpdateObjectState(grandchild.gameObject, newState);
            }
        }
    }


    public void EnableSingleBulb(char singleCharacter, bool state)
    {
        int index;
        print($"ENABLING SINGLE BULB FOR {singleCharacter}");
        if (KeyRowTop.Contains(singleCharacter))
        {
            index = Array.IndexOf(KeyRowTop, singleCharacter);
            FindAndEnableBulb(BulbTop, index, state);
        }
        else if (KeyRowMid.Contains(singleCharacter))
        {
            index = Array.IndexOf(KeyRowMid, singleCharacter);
            FindAndEnableBulb(BulbMiddle, index, state);
        }
        else if (KeyRowBot.Contains(singleCharacter))
        {
            index = Array.IndexOf(KeyRowBot, singleCharacter);
            FindAndEnableBulb(BulbBottom, index, state);
        }
        else return;
    }

    public void FindAndEnableBulb(GameObject rowObject, int index, bool newState)
    {
        int count = -1;
        foreach (Transform child in rowObject.transform)
        {
            count++;
            print("FINDING BULB");
            if (count != index) continue;
            // Find the specific grandchild inside this child by its exact name
            Transform grandchild = child.Find("Bulb");
            print("FOUND BULB");
            if (grandchild != null)
            {
                // Grab the component you want (replace Image with your component type)
                UpdateObjectState(grandchild.gameObject, newState);
            }
        }
    }

    public void EnableSpareBulb(bool newState)
    {
        foreach (Transform child in SpareBulbObject.transform)
        {
            UpdateObjectState(child.gameObject, newState);
        }
    }


/// <summary>
/// 
/// </summary>


    public void EnableKeySheet(bool keysheet)
    {
        UpdateObjectState(KeySheet, keysheet);
    }

    public void EnableBin(bool bin)
    {
        // UpdateObjectState(Bin, bin);
        Bin.GetComponent<CapsuleCollider>().enabled = bin;
        Bin.GetComponent<MeshCollider>().enabled = bin;
        Bin.GetComponent<Interactable>().enabled = bin;
    }


//////////////////
/// 
/// 


    public void EnablePlugState(bool plug1state, bool plug2state, bool plug3state)
    {
        plug1.UpdatePlugInteractable(plug1state);
        plug2.UpdatePlugInteractable(plug2state);
        plug3.UpdatePlugInteractable(plug3state);
    }

}
