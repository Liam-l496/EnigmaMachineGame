using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChoosingMessageScript : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private GameObject ChooseMessageCanvas;
    
    [Header("Decision Variable")]
    public int decisionMade = 0;
    
        // Start is called before the first frame update
    void Start()
    {
        ChooseMessageCanvas.SetActive(true);
    }

    public void ClickedRetreatButton()
    {
        decisionMade = 2;
    }

    public void ClickedReinforcementButton()
    {
        decisionMade = 1;
    }

    public void CloseEverything()
    {
        ChooseMessageCanvas.SetActive(false);
    }


}
