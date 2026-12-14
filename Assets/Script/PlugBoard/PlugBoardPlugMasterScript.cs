using System.Collections;
using System.Collections.Generic;
using GogoGaga.OptimizedRopesAndCables;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class PlugBoardPlugMasterScript : MonoBehaviour
{
    [Header("Plugs")]
    // plug 1 = initial left side
    // If plug1 character is goes in, do not reverse direction 
    public PlugBoardPlugScript plug1;
    private Transform plug1Transform;
    private char plug1Char;
    public PlugBoardPlugScript plug2;
    private Transform plug2Transform;
    private char plug2Char;

    public bool setPlugBoard = false;

    [Header("Rope")]
    public RopeElectricityWire rope; 

    [Header("Story Mode Variable")]
    public bool storyModeLock = false;

    // Start is called before the first frame update
    void Start()
    {
        plug1Transform = plug1.GetComponent<Transform>();
        plug2Transform = plug2.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((plug1.plugBoardChar != ' ' && plug1.plugBoardChar != '\0' && plug1.plugBoardChar != '\\') && 
            (plug2.plugBoardChar != ' ' && plug2.plugBoardChar != '\0' && plug2.plugBoardChar != '\\') && 
            !setPlugBoard)
            {

            bool cond1 = plug1.plugBoardChar != ' ' || plug1.plugBoardChar != '\0';
            bool cond2 = plug2.plugBoardChar != ' ' || plug2.plugBoardChar != '\0';
            bool fullResult = cond1 && cond2 && !setPlugBoard;

            Debug.Log($"plug1.plugBoardChar: '{plug1.plugBoardChar}' (ASCII {(int)plug1.plugBoardChar}) | " +
                    $"plug2.plugBoardChar: '{plug2.plugBoardChar}' (ASCII {(int)plug2.plugBoardChar}) | " +
                    $"setPlugBoard: {setPlugBoard} | " +
                    $"cond1: {cond1} && cond2: {cond2} && !setPlugBoard: {!setPlugBoard} => Result: {fullResult}");

            GameManagerScript.Instance.SetPlugBoard(plug1.plugBoardChar, plug2.plugBoardChar);
            print($"{plug1.plugBoardChar}, {plug2.plugBoardChar}, {this}");
            GameManagerScript.Instance.SetPlugBoardObjectDictionary(plug1.plugBoardChar, plug2.plugBoardChar, this);
            setPlugBoard = true;
            plug1Char = plug1.plugBoardChar;
            plug2Char = plug2.plugBoardChar;
        }
        else if (setPlugBoard && (plug1.plugBoardChar == ' ' || plug2.plugBoardChar == ' '))
        {
            GameManagerScript.Instance.ResetPlugBoard(plug1Char, plug2Char);
            GameManagerScript.Instance.ResetPlugBoardObjectDictionary(plug1Char, plug2Char);
            setPlugBoard = false;
            plug1Char = plug1.plugBoardChar;
            plug2Char = plug2.plugBoardChar;
        }
    }

    public void StartElectricDirection(char character)
    {
        if (character == plug1Char)
        {
            rope.SetReverseDirection(true, true);
        }
        else if (character == plug2Char)
        {
            rope.SetReverseDirection(false, true);
        }
    }

    public RopeElectricityWire StartElectricity(int startingCharInt)
    {
        char startingChar = (char)('A' + startingCharInt);
        StartElectricDirection(startingChar);
        rope.StartElectricity();
        return rope;
    }

    public RopeElectricityWire StopElectricity()
    {
        rope.StopElectricity();
        return rope;
    }

    public bool ElectricityOn()
    {
        return rope.IsOn;
    }

    public bool ElectricityOff()
    {
        return rope.IsOff;
    }

    // public void UpdatePlugInteractable(bool interactableState)
    // {
    //     bool newState = interactableState && !storyModeLock;
    //     print($"NEW STATE: {newState}");
    //     plug1.interactable.enabled = newState;
    //     plug1.boxCollider1.enabled = newState;
    //     plug1.boxCollider2.enabled = newState;
    //     plug2.interactable.enabled = newState;
    //     plug2.boxCollider1.enabled = newState;
    //     plug2.boxCollider2.enabled = newState;
    // }


    public void UpdatePlugInteractable(bool interactableState)
    {
        bool newState = interactableState && !storyModeLock;
        Debug.Log($"NEW STATE: {newState}", this);

        SetPlugState(plug1, newState);
        SetPlugState(plug2, newState);
    }

    private void SetPlugState(PlugBoardPlugScript plug, bool state)
    {
        if (plug == null)
        {
            Debug.LogWarning("Plug reference is missing or has been destroyed.", this);
            return;
        }

        if (plug.interactable != null) plug.interactable.enabled = state;
        if (plug.boxCollider1 != null) plug.boxCollider1.enabled = state;
        if (plug.boxCollider2 != null) plug.boxCollider2.enabled = state;
    }

    public bool NotPluggedIn()
    {
        bool isUnplugged = (plug1.plugBoardChar == ' ' || plug1.plugBoardChar == '\0' || plug1.plugBoardChar == '\\') && 
            (plug2.plugBoardChar == ' ' || plug2.plugBoardChar == '\0' || plug2.plugBoardChar == '\\');
        // bool isUnplugged = plug1.plugBoardChar == ' ' && plug2.plugBoardChar == ' ';
        
        // string FormatChar(char c) => c == '\0' ? "\\0 (null)" : $"'{c}'";
        // Debug.Log($"[Plug Check] plug1.plugBoardChar: {FormatChar(plug1.plugBoardChar)} | plug2.plugBoardChar: {FormatChar(plug2.plugBoardChar)} | NotPluggedIn: {isUnplugged}");
        
        return isUnplugged;
    }
}
