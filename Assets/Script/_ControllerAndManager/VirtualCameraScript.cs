using UnityEngine;
using Cinemachine;
using UnityEditor.AssetImporters;

public class VirtualCameraScript : MonoBehaviour
{
    [Header("Camera Object")]
    public CinemachineVirtualCamera cameraStarting;
    public CinemachineVirtualCamera cameraOverall;
    public CinemachineVirtualCamera cameraRotorWindow;
    public CinemachineVirtualCamera cameraBlackCoverFlap;
    public CinemachineVirtualCamera cameraBlackCoverFlapHigh;
    public CinemachineVirtualCamera cameraLeftSide;
    public CinemachineVirtualCamera cameraPlugBoard;
    public CinemachineVirtualCamera cameraKeyBoard;
    public CinemachineVirtualCamera cameraRotor;
    public CinemachineVirtualCamera cameraRotorLeftSide;
    public GameObject cameraLeftSideLight;
    public CinemachineVirtualCamera cameraLampBoard;
    public CinemachineVirtualCamera cameraPowerKnob;
    
    public CinemachineVirtualCamera cameraRatchetAndPawl;
    public GameObject cameraRatchetAndPawlLight;

    public CinemachineVirtualCamera cameraMiddleRotor;
    public GameObject cameraMiddleRotorLight;

    public CinemachineVirtualCamera cameraMiddleRotorZoomedOut;

    public CinemachineVirtualCamera cameraThirdRotor;
    public GameObject cameraThirdRotorLight;

    public CinemachineVirtualCamera cameraReflector;
    public GameObject cameraReflectorLight;

    public CinemachineVirtualCamera cameraPowerCableIn;
    public CinemachineVirtualCamera cameraPowerToSwitchRight;
    public CinemachineVirtualCamera cameraPowerToSwitchLeft;
    public CinemachineVirtualCamera cameraSwitchToPlug;
    public CinemachineVirtualCamera cameraRotorZoomIn;
    
    public CinemachineVirtualCamera cameraKeySwitchAFront;
    public GameObject cameraKeySwitchAFrontLight;
    public CinemachineVirtualCamera cameraKeySwitchABack;
    public GameObject cameraKeySwitchABackLight;


    public CinemachineVirtualCamera cameraKeySwitchLFront;
    public GameObject cameraKeySwitchLFrontLight;
    public CinemachineVirtualCamera cameraKeySwitchLBack;
    public GameObject cameraKeySwitchLBackLight;

    public CinemachineVirtualCamera cameraPlugBoardA;
    public GameObject cameraPlugBoardALight;
    public CinemachineVirtualCamera cameraPlugBoardB;
    public GameObject cameraPlugBoardBLight;
    public CinemachineVirtualCamera cameraPlugBoardL;
    public GameObject cameraPlugBoardLLight;
    public CinemachineVirtualCamera cameraPowerInteractable;
    public CinemachineVirtualCamera cameraExtraBulbInteractable;
    public CinemachineVirtualCamera cameraGreenGlassInteractable;
    public CinemachineVirtualCamera cameraInstructionInteractable;
    public CinemachineVirtualCamera cameraExtraPlugInteractable;






    


    public const int CAMERA_ACTIVE = 20;
    public const int CAMERA_DEACTIVE = 10;

    // public static event Action BlackCoverFlapUp;
    // public static bool BlackCoverFlapUpEnabled = false;



    void Start()
    {
        ActivateCameraStarting();
    }

    private void DeactiveAllCamera()
    {
        cameraStarting.Priority = CAMERA_DEACTIVE;
        cameraOverall.Priority = CAMERA_DEACTIVE;
        cameraRotorWindow.Priority = CAMERA_DEACTIVE;
        cameraBlackCoverFlap.Priority = CAMERA_DEACTIVE;
        cameraBlackCoverFlapHigh.Priority = CAMERA_DEACTIVE;
        cameraLeftSide.Priority = CAMERA_DEACTIVE;
        cameraPlugBoard.Priority = CAMERA_DEACTIVE;
        cameraKeyBoard.Priority = CAMERA_DEACTIVE;
        cameraRotor.Priority = CAMERA_DEACTIVE;
        cameraRotorLeftSide.Priority = CAMERA_DEACTIVE;
        cameraLampBoard.Priority = CAMERA_DEACTIVE;
        cameraPowerKnob.Priority = CAMERA_DEACTIVE;

        cameraRatchetAndPawl.Priority = CAMERA_DEACTIVE;
        // cameraRatchetAndPawlLight.SetActive(false);

        cameraMiddleRotor.Priority = CAMERA_DEACTIVE;
        // cameraMiddleRotorLight.SetActive(false);

        cameraMiddleRotorZoomedOut.Priority = CAMERA_DEACTIVE;

        cameraThirdRotor.Priority = CAMERA_DEACTIVE;
        // cameraThirdRotorLight.SetActive(false);


        cameraReflector.Priority = CAMERA_DEACTIVE;
        // cameraReflectorLight.SetActive(false);

        cameraPowerCableIn.Priority = CAMERA_DEACTIVE;
        cameraPowerToSwitchRight.Priority = CAMERA_DEACTIVE;
        cameraPowerToSwitchLeft.Priority = CAMERA_DEACTIVE;
        cameraSwitchToPlug.Priority = CAMERA_DEACTIVE;
        cameraRotorZoomIn.Priority = CAMERA_DEACTIVE;

        cameraKeySwitchAFront.Priority = CAMERA_DEACTIVE;
        // cameraKeySwitchABackLight.SetActive(false);
        cameraKeySwitchABack.Priority = CAMERA_DEACTIVE;
        // cameraKeySwitchABackLight.SetActive(false);

        cameraKeySwitchLFront.Priority = CAMERA_DEACTIVE;
        // cameraKeySwitchLBackLight.SetActive(false);
        cameraKeySwitchLBack.Priority = CAMERA_DEACTIVE;
        // cameraKeySwitchLBackLight.SetActive(false);

        cameraPlugBoardA.Priority = CAMERA_DEACTIVE;
        cameraPlugBoardB.Priority = CAMERA_DEACTIVE;
        cameraPlugBoardL.Priority = CAMERA_DEACTIVE;

        cameraPowerInteractable.Priority = CAMERA_DEACTIVE;
        cameraExtraBulbInteractable.Priority = CAMERA_DEACTIVE;
        cameraGreenGlassInteractable.Priority = CAMERA_DEACTIVE;
        cameraInstructionInteractable.Priority = CAMERA_DEACTIVE;
        cameraExtraPlugInteractable.Priority = CAMERA_DEACTIVE;

        // DeactivateAllActions();
    }

    public void ActivateCameraStarting()
    {
        DeactiveAllCamera();
        cameraStarting.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraOverall()
    {
        DeactiveAllCamera();
        cameraOverall.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraRotorWindow()
    {
        DeactiveAllCamera();
        cameraRotorWindow.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraBlackCoverFlap()
    {
        DeactiveAllCamera();
        cameraBlackCoverFlap.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraBlackCoverFlapHigh()
    {
        DeactiveAllCamera();
        cameraBlackCoverFlapHigh.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraLeftSide()
    {
        DeactiveAllCamera();
        cameraLeftSide.Priority = CAMERA_ACTIVE;
    }

    public void ActivateActuatorBarLight(bool newState)
    {
        cameraLeftSideLight.SetActive(newState);
    }

    public void ActivateCameraPlugBoard()
    {
        DeactiveAllCamera();
        cameraPlugBoard.Priority = CAMERA_ACTIVE;
    }
    
    public void ActivateCameraKeyBoard()
    {
        DeactiveAllCamera();
        cameraKeyBoard.Priority = CAMERA_ACTIVE;
    }    
    public void ActivateCameraRotor()
    {
        DeactiveAllCamera();
        cameraRotor.Priority = CAMERA_ACTIVE;
    }    

    public void ActivateCameraRotorLeftSide()
    {
        DeactiveAllCamera();
        cameraRotorLeftSide.Priority = CAMERA_ACTIVE;
    }    


    public void ActivateCameraLampBoard()
    {
        DeactiveAllCamera();
        cameraLampBoard.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraPowerKnob()
    {
        DeactiveAllCamera();
        cameraPowerKnob.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraRatchetAndPawl()
    {
        DeactiveAllCamera();
        cameraRatchetAndPawl.Priority = CAMERA_ACTIVE;
        // cameraRatchetAndPawlLight.SetActive(true);
    }

    public void ActivateCameraRatchetAndPawlLight(bool newState)
    {
        cameraRatchetAndPawlLight.SetActive(newState);
    }

    public void ActivateCameraReflector()
    {
        DeactiveAllCamera();
        cameraReflector.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraReflectorLight(bool newState)
    {
        cameraReflectorLight.SetActive(newState);
    }

    public void ActivateCameraPowerCableIn()
    {
        DeactiveAllCamera();
        cameraPowerCableIn.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraPowerToSwitchRight()
    {
        DeactiveAllCamera();
        cameraPowerToSwitchRight.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraPowerToSwitchLeft()
    {
        DeactiveAllCamera();
        cameraPowerToSwitchLeft.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraSwitchToPlug()
    {
        DeactiveAllCamera();
        cameraSwitchToPlug.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraRotorZoomIn()
    {
        DeactiveAllCamera();
        cameraRotorZoomIn.Priority = CAMERA_ACTIVE;
    }

    
    public void ActivateCameraKeySwitchAFront()
    {
        DeactiveAllCamera();
        cameraKeySwitchAFront.Priority = CAMERA_ACTIVE;
        cameraKeySwitchAFrontLight.SetActive(true);
    }

    // public void ActivateCameraKeySwitchAFrontLight(bool newState)
    // {
    //     cameraKeySwitchAFrontLight.SetActive(newState);
    // }

    public void ActivateCameraKeySwitchABack()
    {
        DeactiveAllCamera();
        cameraKeySwitchABack.Priority = CAMERA_ACTIVE;
        cameraKeySwitchABackLight.SetActive(true);
    }

    public void ActivateCameraKeySwitchLFront()
    {
        DeactiveAllCamera();
        cameraKeySwitchLFront.Priority = CAMERA_ACTIVE;
        cameraKeySwitchLFrontLight.SetActive(true);
    }

    public void ActivateCameraKeySwitchLBack()
    {
        DeactiveAllCamera();
        cameraKeySwitchLBack.Priority = CAMERA_ACTIVE;
        cameraKeySwitchLBackLight.SetActive(true);
    }


    public void ActivateCameraPlugBoardA()
    {
        DeactiveAllCamera();
        cameraPlugBoardA.Priority = CAMERA_ACTIVE;
    }    

    public void ActivateCameraPlugboardALight(bool newState)
    {
        cameraPlugBoardALight.SetActive(newState);
    }

    public void ActivateCameraPlugBoardB()
    {
        DeactiveAllCamera();
        cameraPlugBoardB.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraPlugboardBLight(bool newState)
    {
        cameraPlugBoardBLight.SetActive(newState);
    }

    public void ActivateCameraPlugBoardL()
    {
        DeactiveAllCamera();
        cameraPlugBoardL.Priority = CAMERA_ACTIVE;
    }

    public void ActivateCameraPlugboardLLight(bool newState)
    {
        cameraPlugBoardLLight.SetActive(newState);
    }

    public void ActivateCameraMiddleRotor()
    {
        DeactiveAllCamera();
        cameraMiddleRotor.Priority = CAMERA_ACTIVE;
        // cameraMiddleRotorLight.SetActive(true);
    }

    public void ActivateCameraMiddleRotorLight(bool newState)
    {
        cameraMiddleRotorLight.SetActive(newState);
    }


    public void ActivateCameraMiddleRotorZoomedOut()
    {
        DeactiveAllCamera();
        cameraMiddleRotorZoomedOut.Priority = CAMERA_ACTIVE;
        // cameraMiddleRotorLight.SetActive(true);
    }


    public void ActivateCameraThirdRotor()
    {
        DeactiveAllCamera();
        cameraThirdRotor.Priority = CAMERA_ACTIVE;
        cameraThirdRotorLight.SetActive(true);
    }

    public void ActivateCameraPowerInteractable()
    {
        DeactiveAllCamera();
        cameraPowerInteractable.Priority = CAMERA_ACTIVE;
    }
    public void ActivateCameraExtraBulbInteractable()
    {
        DeactiveAllCamera();
        cameraExtraBulbInteractable.Priority = CAMERA_ACTIVE;
    }
    public void ActivateCameraGreenGlassInteractable()
    {
        DeactiveAllCamera();
        cameraGreenGlassInteractable.Priority = CAMERA_ACTIVE;
    }
    public void ActivateCameraInstructionInteractable()
    {
        DeactiveAllCamera();
        cameraInstructionInteractable.Priority = CAMERA_ACTIVE;
    }
    public void ActivateCameraExtraPlugInteractable()
    {
        DeactiveAllCamera();
        cameraExtraPlugInteractable.Priority = CAMERA_ACTIVE;
    }
}
