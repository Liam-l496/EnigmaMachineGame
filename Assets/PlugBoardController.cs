using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlugBoardController : MonoBehaviour
{
    [SerializeField] private GameObject plugPrefab;
    [SerializeField] private Transform summonPosition;
    [SerializeField] private SceneDeclutterAnimator declutterAnimator;
    [SerializeField] private VirtualCameraScript virtualCamera;
    [SerializeField] private GameObject AddPlugButton; 

    private readonly List<GameObject> plugList = new List<GameObject>();
    private readonly List<GameObject> unpluggedPlugOrder = new List<GameObject>();
    private readonly List<GameObject> deletePlugList = new List<GameObject>();

    private void Awake()
    {
        if (declutterAnimator == null)
        {
            declutterAnimator = GetComponent<SceneDeclutterAnimator>();
        }
    }

    private void Update()
    {
        CheckAllPlugged();
        CheckDeletingPlug();
        UpdateAddPlugButton();
        UpdatePlugCollision(virtualCamera.cameraPlugBoard.Priority > virtualCamera.cameraOverall.Priority);
    }

    private void UpdateAddPlugButton()
    {
        AddPlugButton.SetActive(virtualCamera.cameraPlugBoard.Priority > virtualCamera.cameraOverall.Priority);
    }

    public void CreatePlug()
    {
        if (!AreAllPlugsPluggedIn())
        {
            return;
        }

        CreateNewPlug();
    }

    private bool AreAllPlugsPluggedIn()
    {
        for (int i = plugList.Count - 1; i >= 0; i--)
        {
            if (plugList[i] == null)
            {
                plugList.RemoveAt(i);
                continue;
            }

            PlugBoardPlugMasterScript plugScript = plugList[i].GetComponent<PlugBoardPlugMasterScript>();
            if (plugScript == null || !plugScript.setPlugBoard)
            {
                return false;
            }
        }

        return true;
    }

    private void CreateNewPlug()
    {
        GameObject newPlug = Instantiate(plugPrefab, summonPosition.position, Quaternion.identity);
        plugList.Add(newPlug);
        unpluggedPlugOrder.Add(newPlug);

        if (declutterAnimator != null)
        {
            declutterAnimator.AnimateDown(newPlug);
        }
    }

    private void CheckAllPlugged()
    {
        for (int i = plugList.Count - 1; i >= 0; i--)
        {
            GameObject plugObj = plugList[i];
            if (plugObj == null)
            {
                plugList.RemoveAt(i);
                continue;
            }

            PlugBoardPlugMasterScript plugScript = plugObj.GetComponent<PlugBoardPlugMasterScript>();
            if (plugScript == null)
            {
                continue;
            }

            if (plugScript.setPlugBoard)
            {
                // Plug is properly connected on both ends; clear it from the removed queue
                unpluggedPlugOrder.Remove(plugObj);
            }
            else if (!unpluggedPlugOrder.Contains(plugObj))
            {
                // Record the order in which plugs become unplugged
                unpluggedPlugOrder.Add(plugObj);
            }
        }

        // Keep reference list clean in case an object was destroyed externally
        unpluggedPlugOrder.RemoveAll(item => item == null);

        // If more than one plug is currently unplugged, lift up and queue the earlier one for deletion
        while (unpluggedPlugOrder.Count > 1)
        {
            GameObject earlierPlug = unpluggedPlugOrder[0];
            unpluggedPlugOrder.RemoveAt(0);
            plugList.Remove(earlierPlug);

            if (earlierPlug != null && !deletePlugList.Contains(earlierPlug))
            {
                deletePlugList.Add(earlierPlug);
                if (declutterAnimator != null)
                {
                    declutterAnimator.AnimateUp(earlierPlug);
                }
            }
        }
    }

    private void CheckDeletingPlug()
    {
        if (deletePlugList.Count == 0)
        {
            return;
        }

        // Wait until the lift-up animation completes before destroying the objects
        if (declutterAnimator != null && declutterAnimator.CurrentlyInAnimation)
        {
            return;
        }

        foreach (GameObject plugObj in deletePlugList)
        {
            if (plugObj != null)
            {
                Destroy(plugObj);
            }
        }

        deletePlugList.Clear();
    }

    public bool CanCloseLid()
    {
        if (unpluggedPlugOrder.Count == 0) return true;
        else if (unpluggedPlugOrder.Count > 1) return false;

        return unpluggedPlugOrder[0].GetComponent<PlugBoardPlugMasterScript>().NotPluggedIn();
    }

    public void DeleteLastPlug()
    {
        if (unpluggedPlugOrder.Count <= 0 ) return;
        GameObject earlierPlug = unpluggedPlugOrder[0];
        unpluggedPlugOrder.RemoveAt(0);
        plugList.Remove(earlierPlug);

        if (earlierPlug != null && !deletePlugList.Contains(earlierPlug))
        {
            deletePlugList.Add(earlierPlug);
            if (declutterAnimator != null)
            {
                declutterAnimator.AnimateUp(earlierPlug);
            }
        }
    }

    public void UpdatePlugCollision(bool activate)
    {
        UpdatePlugCollision(plugList, activate);
        UpdatePlugCollision(unpluggedPlugOrder, activate);
        UpdatePlugCollision(deletePlugList, activate);

    }

    private void UpdatePlugCollision(List<GameObject> plugList, bool state) 
    {
        foreach (GameObject plugs in plugList) {
            plugs.GetComponent<PlugBoardPlugMasterScript>().UpdatePlugInteractable(state);
        }
    }

}