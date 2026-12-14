using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System;

public class TextBoxManagerScript : MonoBehaviour
{

    public static TextBoxManagerScript Instance;

    [Header("Encryption Text")]
    [SerializeField] GameObject EncryptionTextObject;
    [SerializeField] TextMeshProUGUI plainTextBox;
    [SerializeField] TextMeshProUGUI cipherTextBox;

    private int plainTextInt = 0;
    private int cipherTextInt = 0;

    public string plainText = "";
    public string cipherText = "";

    [Header("Colours")]
    public string typedColorHex = "#4CAF50"; 
    public string untypedColorHex = "#FFFFFF";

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

    void Update()
    {
        if (EncryptionTextObject.activeSelf) UpdateAllDisplay();
    }


    public void UpdateAllDisplay()
    {
        string typedPart;
        string remainingPart;

        typedPart = plainText.Substring(0, plainTextInt);
        remainingPart = plainText.Substring(plainTextInt);
        plainTextBox.text = $"<color={typedColorHex}>{typedPart}</color><color={untypedColorHex}>{remainingPart}</color>";

        typedPart = cipherText.Substring(0, cipherTextInt);
        remainingPart = cipherText.Substring(cipherTextInt);
        cipherTextBox.text = $"<color={typedColorHex}>{typedPart}</color><color={untypedColorHex}>{remainingPart}</color>";
    }

    public void UpdateEncryptionTextBox(bool state)
    {
        EncryptionTextObject.SetActive(state);   
        if (!state)
        {
            SetPlainText("");
            SetCipherText("");
        }     
    }

    public void CentreText()
    {
        // Calculate the actual width of the complete sentence
        float textWidthPlain = plainTextBox.GetPreferredValues(plainText).x;
        float textWidthCipher = plainTextBox.GetPreferredValues(cipherText).x;
        float textWidth = Math.Max(textWidthPlain, textWidthCipher);

        // Configure both text boxes
        RectTransform plainRect = plainTextBox.rectTransform;
        RectTransform cipherRect = cipherTextBox.rectTransform;

        // Set their widths to match the sentence
        plainRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal, textWidth);

        cipherRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal, textWidth);

        // Calculate the left edge of the sentence
        float leftPosition = -textWidth / 2f;

        // Position both text boxes
        plainRect.anchoredPosition = new Vector2(
            leftPosition, plainRect.anchoredPosition.y);

        cipherRect.anchoredPosition = new Vector2(
            leftPosition, cipherRect.anchoredPosition.y);
    }

    public void HideText()
    {
        SetPlainText("");
        SetCipherText("");
        EncryptionTextObject.SetActive(false);
    }

    public void ShowText()
    {
        EncryptionTextObject.SetActive(true);
    }


// Plain

    public void SetPlainText(string newText)
    {
        ShowText();
        plainText = newText;
        plainTextInt = 0;
        CentreText();
    }

    public void AddPlainText(string newText)
    {
        plainText += newText;
    }

    public void IncrementColourPlainText(int incrementAmount)
    {
        plainTextInt += incrementAmount;
    }

    public void AddColourPlainText(string newText)
    {
        AddPlainText(newText);
        IncrementColourPlainText(newText.Length);
    }




// Cipher


    public void SetCipherText(string newText)
    {
        ShowText();
        cipherText = newText;
        cipherTextInt = 0;
        CentreText();
    }

    public void AddCipherText(string newText)
    {
        cipherText += newText;
    }

    public void IncrementColourCipherText(int incrementAmount)
    {
        cipherTextInt += incrementAmount;
    }

    public void AddColourCipherText(string newText)
    {
        AddCipherText(newText);
        IncrementColourCipherText(newText.Length);
    }



}
