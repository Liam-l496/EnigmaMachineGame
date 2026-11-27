using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MorseButtonScript : MonoBehaviour
{

    public char letter;
    public string morseCodeString;

    [Header("Text fields code object")]
    public TMP_Text letterText;
    public TMP_Text morseCodeText;

    // Start is called before the first frame update
    void Start()
    {
        letterText.text = letter.ToString();
        morseCodeText.text = morseCodeString; 
    }

    public void SendAnswer()
    {
        MorseCodeScript.Instance.PressAnswer(letter);
    }
}
