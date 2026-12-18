using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Localization.PropertyVariants.TrackedProperties;
using System;

public class MorseCodeScript : MonoBehaviour
{

    public static MorseCodeScript Instance;

    [Header("UI Reference")]
    public TMP_Text[] morseCodeQuestionText;

    [Header("Correct Guesses")]
    public char[] correctAnswersChar = new char[] {'S', 'X', 'D', 'B', 'K'};
    public int correctAnswerIndex = 0;
    
    [Header("Story Mode Variables")]
    public bool finished = false;
    public bool mistake = false;
    public bool correct = false;

    private string[] morseCodes =
    {
        "- —", "— - - -", "— - — -", "— - -", "-", "- - — -",
        "— — -", "- - - -", "- -", "- — — —", "— - —", "- — - -",
        "— —", "— -", "— — —", "- — — -", "— — - —", "- — -",
        "- - -", "—", "- - —", "- - - —", "- — —", "— - - —",
        "— - — —", "— — - -"
    };

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    // Start is called before the first frame update
    void Start()
    {
        int index = 0;
        foreach (char character in correctAnswersChar)
        {
            morseCodeQuestionText[index].text = morseCodes[character - 'A'];
            index++;
        } 
    }

    public void PressAnswer(char character)
    {
        GuessAnswer(character);
    }

    private bool CompareMorseCode(char character)
    {
        return correctAnswersChar[correctAnswerIndex] == character;
    }

    private void GuessAnswer(char character)
    {
        if (CompareMorseCode(character))
        {
            morseCodeQuestionText[correctAnswerIndex].text = character.ToString();
            correctAnswerIndex++;
            correct = true;
        }
        else
        {
            print("WRONG ANSWER");
            mistake = true;
        }
        
        if (correctAnswerIndex >= morseCodeQuestionText.Length)
        {
            print("Finished");
            finished = true;
        } 
    }

}
