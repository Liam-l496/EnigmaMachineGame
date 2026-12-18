using System;
using Unity.VisualScripting;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.PropertyVariants.TrackedProperties;
using System.Linq;


public class StoryHelperScript : MonoBehaviour
{

    public static StoryHelperScript Instance;

    public bool StoryHelperEnabled = true;

    [Header("Colour")]
    public Color HelperColour = Color.cyan;

    [Header("Objects")]
    public GameObject PowerLever;
    public GameObject ReflectorHolder;
    public GameObject RotorWindow;
    public GameObject BlackFlap;
    public GameObject KeyBoardHolder;
    public GameObject rotor1;
    public GameObject rotor2;
    public GameObject rotor3;
    public GameObject pinkSheet;
    public GameObject plugBoardLid;

    [Header("Keys")]
    public GameObject KeysTop;
    public GameObject KeysMid;
    public GameObject KeysBot;

    [Header("Bulb")]
    public GameObject BulbsTop;
    public GameObject BulbsMid;
    public GameObject BulbsBot;

    [Header("Instruction Board")]
    public GameObject InstructionBoard;
    public GameObject InstructionBoardTable;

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

    private bool CheckStoryHelperEnabled()
    {
        return StoryHelperEnabled;
    }

    private void EnableOutline(GameObject newObject)
    {
        if (OutlineManager.GetOutlineState(newObject) == OutlineManager.OutlineState.Solid) return;
        OutlineManager.SetOutline(newObject, HelperColour);
    }

    private void EnablePulsing(GameObject newObject)
    {
        if (OutlineManager.GetOutlineState(newObject) == OutlineManager.OutlineState.Pulsing) return;
        OutlineManager.PulseOutline(newObject, HelperColour);
    }

    private void DisableOutline(GameObject newObject)
    {
        OutlineManager.RemoveOutline(newObject);
    }

    public void HelperPowerLever(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(PowerLever);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(PowerLever);
        }
        else if (!pulse)
        {
            EnableOutline(PowerLever);
        }
    }

    public void HelperReflectorHolder(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(ReflectorHolder);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(ReflectorHolder);
        }
        else if (!pulse)
        {
            EnableOutline(ReflectorHolder);
        }
    }

    public void HelperRotorWindow(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(RotorWindow);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(RotorWindow);
        }
        else if (!pulse)
        {
            EnableOutline(RotorWindow);
        }
    }

    public void HelperBlackFlap(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(BlackFlap);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(BlackFlap);
        }
        else if (!pulse)
        {
            EnableOutline(BlackFlap);
        }
    }

    public void HelperKeyBoardHolder(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(KeyBoardHolder);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(KeyBoardHolder);
        }
        else if (!pulse)
        {
            EnableOutline(KeyBoardHolder);
        }
    }

    public void HelperRotor(bool activateHelper=true, bool pulse=true, bool rotor1B=true, bool rotor2B=true, bool rotor3B=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(rotor1);
            DisableOutline(rotor2);
            DisableOutline(rotor3);
            return;
        }
        else if (pulse)
        {
            if (rotor1B) EnablePulsing(rotor1);
            if (rotor2B) EnablePulsing(rotor2);
            if (rotor3B) EnablePulsing(rotor3);
        }
        else if (!pulse)
        {
            if (rotor1B) EnableOutline(rotor1);
            if (rotor2B) EnableOutline(rotor2);
            if (rotor3B) EnableOutline(rotor3);
        }
    }

    public void HelperPlugBoardLid(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(plugBoardLid);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(plugBoardLid);
        }
        else if (!pulse)
        {
            EnableOutline(plugBoardLid);
        }
    }



    public void HelperAllKeys(bool activateHelper=true, bool pulse=true)
    {
        HelperKeyMultiple("ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray(), activateHelper, pulse);
    }

    public void HelperKeyMultiple(char[] charArray,  bool activateHelper=true, bool pulse=true)
    {
        foreach (char character in charArray)
        {
            HelperKeySingle(character, activateHelper, pulse);
        }
    }

    public void HelperKeySingle(char character, bool activateHelper=true, bool pulse=true)
    {
        GameObject keyToActivate = FindKeyRow(character);
        if (!CheckStoryHelperEnabled() || !activateHelper)
        {
            DisableOutline(keyToActivate);
        }
        else if (pulse)
        {
            EnablePulsing(keyToActivate);
        }
        else if (!pulse)
        {
            EnablePulsing(keyToActivate);
        }
    }

    private char[] KeyRowTop = new char[] {'Q', 'W', 'E', 'R', 'T', 'Z', 'U', 'I', 'O'};
    private char[] KeyRowMid = new char[] {'A', 'S', 'D', 'F', 'G', 'H', 'J', 'K'};
    private char[] KeyRowBot = new char[] {'P', 'Y', 'X', 'C', 'V', 'B', 'N', 'M', 'L'};

    private GameObject FindKeyRow(char character)
    {
        int index;
        if (KeyRowTop.Contains(character))
        {
            index = Array.IndexOf(KeyRowTop, character);
            return FindAndEnableKey(KeysTop, index);
        }
        else if (KeyRowMid.Contains(character))
        {
            index = Array.IndexOf(KeyRowMid, character);
            return FindAndEnableKey(KeysMid, index);
        }
        else if (KeyRowBot.Contains(character))
        {
            index = Array.IndexOf(KeyRowBot, character);
            return FindAndEnableKey(KeysBot, index);
        }
        return null;
    }

    private GameObject FindAndEnableKey(GameObject rowObject, int index)
    {
        int count = -1;
        foreach (Transform child in rowObject.transform)
        {
            count++;
            if (count != index) continue;
            Transform grandchild = child.Find("Key");
            return grandchild.gameObject;
        }
        return null;
    }

    public void HelperBulbSingle(char character, bool activateHelper=true, bool pulse=true)
    {
        GameObject bulbToActivate = FindBulbRow(character);
        if (!CheckStoryHelperEnabled() || !activateHelper)
        {
            DisableOutline(bulbToActivate);
        }
        else if (pulse)
        {
            EnablePulsing(bulbToActivate);
        }
        else if (!pulse)
        {
            EnablePulsing(bulbToActivate);
        }
    }

        private GameObject FindBulbRow(char character)
    {
        int index;
        if (KeyRowTop.Contains(character))
        {
            index = Array.IndexOf(KeyRowTop, character);
            return FindAndEnableBulb(BulbsTop, index);
        }
        else if (KeyRowMid.Contains(character))
        {
            index = Array.IndexOf(KeyRowMid, character);
            return FindAndEnableBulb(BulbsMid, index);
        }
        else if (KeyRowBot.Contains(character))
        {
            index = Array.IndexOf(KeyRowBot, character);
            return FindAndEnableBulb(BulbsBot, index);
        }
        return null;
    }

    private GameObject FindAndEnableBulb(GameObject rowObject, int index)
    {
        if (rowObject == null || index < 0 || index >= rowObject.transform.childCount)
        {
            return null;
        }

        Transform child = rowObject.transform.GetChild(index);
        Transform bulbObject = child.Find("Bulb");
        
        return bulbObject != null ? bulbObject.gameObject : null;
    }


    public void HelperPinkSheet(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(pinkSheet);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(pinkSheet);
        }
        else if (!pulse)
        {
            EnableOutline(pinkSheet);
        }
    }



    public void HelperInstructionBoard(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(InstructionBoard);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(InstructionBoard);
        }
        else if (!pulse)
        {
            EnableOutline(InstructionBoard);
        }
    }

    public void HelperInstructionBoardTable(bool activateHelper=true, bool pulse=true)
    {
        if (!CheckStoryHelperEnabled() || !activateHelper) {
            DisableOutline(InstructionBoardTable);
            return;
        }
        else if (pulse)
        {
            EnablePulsing(InstructionBoardTable);
        }
        else if (!pulse)
        {
            EnableOutline(InstructionBoardTable);
        }
    }

}
