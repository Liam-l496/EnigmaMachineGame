using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlugBoardHighlightScript : MonoBehaviour
{

    [Header("PlugBoard A")]
    [SerializeField] GameObject diamondA;
    [SerializeField] GameObject PlugHoleA;

    [Header("PlugBoard B")]
    [SerializeField] GameObject diamondB;
    [SerializeField] GameObject PlugHoleB;

    [Header("PlugBoard L")]
    [SerializeField] GameObject diamondL;
    [SerializeField] GameObject PlugHoleL;

    [Header("Highlight Colour")]
    [SerializeField] Color diamondColor = Color.green;
    [SerializeField] Color plugHoleColor = Color.cyan;


    private void HighlightPlugBoard(GameObject diamond, GameObject plugHole, bool pulse=true)
    {
        if (pulse)
        {
            OutlineManager.PulseOutline(diamond, diamondColor);
            OutlineManager.PulseOutline(plugHole, plugHoleColor);
        }
        else
        {
            OutlineManager.SetOutline(diamond, diamondColor);
            OutlineManager.SetOutline(plugHole, plugHoleColor);
        }
    }

    private void RemoveHighlightPlugBoard(GameObject diamond, GameObject plugHole)
    {
        OutlineManager.RemoveOutline(diamond);
        OutlineManager.RemoveOutline(plugHole);
    }

    public void HighlightPlugA(bool activate=true, bool pulse=true)
    {
        if (activate) HighlightPlugBoard(diamondA, PlugHoleA, pulse);
        else RemoveHighlightPlugBoard(diamondA, PlugHoleA);
    }

    public void HighlightPlugB(bool activate=true, bool pulse=true)
    {
        if (activate) HighlightPlugBoard(diamondB, PlugHoleB, pulse);
        else RemoveHighlightPlugBoard(diamondB, PlugHoleB);
    }    
    
    public void HighlightPlugL(bool activate=true, bool pulse=true)
    {
        if (activate) HighlightPlugBoard(diamondL, PlugHoleL, pulse);
        else RemoveHighlightPlugBoard(diamondL, PlugHoleL);
    }



}
