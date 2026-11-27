using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeySheetScript : MonoBehaviour
{

    public GameObject SettingsToday;
    private Interactable interactable;

    void Start()
    {
        interactable = GetComponent<Interactable>();
    }

    void Update()
    {
        SettingsToday.SetActive(interactable.isSelected);
    }


}
