using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class KeySheetManager : MonoBehaviour
{
    [SerializeField] private GameObject KeySheetObject;
    private KeySheetScript KeySheet;
    [SerializeField] private GameObject RespawnButtonObject;
    [SerializeField] private Transform RespawnLocation;

    [SerializeField] private SceneDeclutterAnimator declutterAnimator;

    void Awake()
    {
        KeySheet = KeySheetObject.GetComponent<KeySheetScript>();
    }


    public void SetRespawnButtonActive(bool activate)
    {
        RespawnButtonObject.SetActive(activate);
    }

    public void RespawnKeySheet()
    {
        ResetGravity();

        KeySheetObject.transform.SetPositionAndRotation(
            RespawnLocation.position,
            RespawnLocation.rotation
        );

        KeySheetObject.SetActive(true);
        KeySheetObject.GetComponent<Interactable>().enabled = true;
        KeySheetObject.GetComponent<BoxCollider>().enabled = true; 
        KeySheet.WritingQuad.SetActive(true);

        KeySheet.Reverse();

        declutterAnimator.AnimateDown(KeySheetObject);

        SetRespawnButtonActive(false);
    }

    private void ResetGravity()
    {
        KeySheet.keySheetRigidBody.isKinematic = true;
        KeySheet.keySheetRigidBody.velocity = Vector3.zero;
        KeySheet.keySheetRigidBody.angularVelocity = Vector3.zero;

        KeySheet.keySheetConstantForce.enabled = false;

    }

}
