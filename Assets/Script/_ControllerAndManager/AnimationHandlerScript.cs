using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using System;
using UnityEditor.Localization.Plugins.XLIFF.V20;

public class AnimationHandlerScript : MonoBehaviour
{

    public static AnimationHandlerScript Instance;

    [Header("Cinemachine")]
    [SerializeField] CinemachineBrain brain;
    public static bool IsBlending { get; private set; }
    public static event Action<bool> OnBlendStateChanged;

    [Header("Virtual Camera Script")]
    [SerializeField] VirtualCameraScript virtualCamera;

    [Header("Box Wooden")]
    [SerializeField] Animator animatorBoxWooden;
    [SerializeField] BoxCollider colliderBoxWoodenLidBig;
    [SerializeField] BoxCollider colliderBoxWoodenLidSmall;
    [SerializeField] BoxCollider colliderPlugBoardFlap;

    [SerializeField] AudioClip WoodenLidOpeningAudio;
    [SerializeField] AudioClip WoodenLidClosingAudio;
    private int openWoodenBoxHash;
    private int plugBoardLidOpenHash;
    [SerializeField] PlugBoardController plugBoardController;

    [Header("Black Cover Flap")]
    [SerializeField] Animator animatorBlackFlapCover;
    [SerializeField] BoxCollider colliderBlackFlapCover;
    [SerializeField] BoxCollider colliderPowerLever;
    [SerializeField] BoxCollider colliderWindowFlap;
    public AudioClip blackFlapOpeningSound;
    public AudioClip blackFlapOpeningSound2;
    public AudioClip blackFlapClosingSound;
    public AudioClip windowFlapSound;
    public AudioClip windowFlapSqueakSound;
    public AudioClip powerKnobSound;
    private int hashBlackFlapCover;
    private int hashPowerLever;
    private int hashWindowFlap;

    public static event Action<bool> WindowFlapUp;
    public static event Action<bool> BlackCoverFlapUp;

    [Header("Reflector")]
    [SerializeField] Animator animatorReflector;
    [SerializeField] BoxCollider colliderReflector;
    public AudioClip reflectorOpeningSound;
    public AudioClip reflectorClosingSound;
    private int hashReflectorHolding;
    public static event Action<bool> ReflectorHolding;

    [Header("BatteryBox")]
    [SerializeField] Animator animatorBatteryBox;
    [SerializeField] BoxCollider colliderBatteryBox;
    private int hashBatteryLidOpen;

    [Header("KeyBoardHolder")]
    // [SerializeField] Animator animatorActuatorBar;
    [SerializeField] BoxCollider colliderKeyBoardHolder;
    // private int hashActuatorBar;

    [Header("Story Mode Variable")]
    public bool storyMode = false;
    public bool mainMenu = false;
    public bool ExtraDetail = false;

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


    void Start()
    {
        openWoodenBoxHash = Animator.StringToHash("boxOpen");
        plugBoardLidOpenHash = Animator.StringToHash("plugBoardLidOpen");
        animatorBoxWooden.speed = 0f;

        hashBlackFlapCover = Animator.StringToHash("isCoverLifting");
        hashPowerLever = Animator.StringToHash("isPowerOn");
        hashWindowFlap = Animator.StringToHash("isWindowLifting");
        
        hashReflectorHolding = Animator.StringToHash("isHolding");

        hashBatteryLidOpen = Animator.StringToHash("BatteryLidOpen");

        // hashActuatorBar = Animator.StringToHash("");
    }

    void Update()
    {
        if (!storyMode && !mainMenu && !ExtraDetail) {
            UpdateColliderWoodenBox();
            UpdateColliderBlackCoverFlap();
            UpdateColliderReflector();
            UpdateColliderBatteryBox();
        }

        if (brain == null) return;

        bool currentlyBlending = brain.IsBlending;

        // Check if the state changed this frame
        if (currentlyBlending != IsBlending)
        {
            IsBlending = currentlyBlending;
            OnBlendStateChanged?.Invoke(IsBlending);
        }
    }

    /// <summary>
    ///  Wooden Box Functions
    /// </summary>
    /// 
    public GameObject woodenLid;
    public void UpdateWoodenLidState()
    {
        animatorBoxWooden.speed = 1f;
        animatorBoxWooden.SetBool(openWoodenBoxHash, !animatorBoxWooden.GetBool(openWoodenBoxHash));
        if (animatorBoxWooden.GetBool(openWoodenBoxHash))
        {
            virtualCamera.ActivateCameraOverall();
            SoundEffectManagerScript.Instance.PlaySoundFXClip(WoodenLidClosingAudio, transform, 1f);
        }
        else
        {
            virtualCamera.ActivateCameraStarting();
            SoundEffectManagerScript.Instance.PlaySoundFXClip(WoodenLidOpeningAudio, transform, 1f);
        }
    }

    public bool ReturnWoodenLidState()
    {
        return animatorBoxWooden.GetBool(openWoodenBoxHash);
    }

    public void UpdatePlugBoardState()
    {
        // plugBoardOpenState = !plugBoardOpenState;
        animatorBoxWooden.SetBool(plugBoardLidOpenHash, !animatorBoxWooden.GetBool(plugBoardLidOpenHash));
        if (animatorBoxWooden.GetBool(plugBoardLidOpenHash))
        {
            virtualCamera.ActivateCameraPlugBoard();
            SoundEffectManagerScript.Instance.PlaySoundFXClip(WoodenLidOpeningAudio, transform, 1f);
        }
        else
        {
            virtualCamera.ActivateCameraOverall();
            SoundEffectManagerScript.Instance.PlaySoundFXClip(WoodenLidClosingAudio, transform, 1f);
            plugBoardController.DeleteLastPlug();
        }
        EnigmaMachineInteractableControllerScript.Instance.EnableSpareBulb(virtualCamera.cameraPlugBoard.Priority <= virtualCamera.cameraOverall.Priority);
    }

    public void UpdatePlugBoardCamera()
    {
        if (!animatorBoxWooden.GetBool(plugBoardLidOpenHash))
        {
            UpdatePlugBoardState();
        }
        else if (virtualCamera.cameraPlugBoard.Priority <= virtualCamera.cameraOverall.Priority)
        {
            virtualCamera.ActivateCameraPlugBoard();
        }
        else
        {
            virtualCamera.ActivateCameraOverall();
        }
        EnigmaMachineInteractableControllerScript.Instance.EnableSpareBulb(virtualCamera.cameraPlugBoard.Priority <= virtualCamera.cameraOverall.Priority);
    }

    public bool ReturnPlugBoardState()
    {
        return animatorBoxWooden.GetBool(plugBoardLidOpenHash);
    }

    private void UpdateColliderWoodenBox()
    {
        bool cannotReactWithLid = !animatorBoxWooden.GetBool(plugBoardLidOpenHash) && !animatorBlackFlapCover.GetBool(hashBlackFlapCover);
        colliderBoxWoodenLidBig.enabled = cannotReactWithLid && !animatorBoxWooden.GetBool(openWoodenBoxHash);
        colliderBoxWoodenLidSmall.enabled = cannotReactWithLid && animatorBoxWooden.GetBool(openWoodenBoxHash);

        colliderPlugBoardFlap.enabled = animatorBoxWooden.GetBool(openWoodenBoxHash) && plugBoardController.CanCloseLid();

        
    }

    /// <summary>
    /// Black Flap Cover Functions
    /// </summary>
    public void UpdateBlackCoverFlapState()
    {
        animatorBlackFlapCover.SetBool(hashBlackFlapCover, !animatorBlackFlapCover.GetBool(hashBlackFlapCover));
        if (animatorBlackFlapCover.GetBool(hashBlackFlapCover))
        {
            BlackCoverFlapUp?.Invoke(true);
            virtualCamera.ActivateCameraBlackCoverFlap();
            SoundEffectManagerScript.Instance.PlaySoundFXClip(blackFlapOpeningSound, transform, 1f);
            SoundEffectManagerScript.Instance.PlaySoundFXClip(blackFlapOpeningSound2, transform, 1f);
            print("+ DISABLING LID STATE");
            ExtraDetailScript.Instance.UpdateLidState(false);
            ExtraDetailScript.Instance.UpdatePowerInteractable(false);
            print("+ DISABLING LID STATE 2");

        }
        else
        {
            BlackCoverFlapUp?.Invoke(false);
            virtualCamera.ActivateCameraOverall();
            SoundEffectManagerScript.Instance.PlaySoundFXClip(blackFlapClosingSound, transform, 1f);
            SoundEffectManagerScript.Instance.PlaySoundFXClip(blackFlapOpeningSound2, transform, 1f);
            print("+ ENABLING LID STATE");
            ExtraDetailScript.Instance.UpdateLidState(true);
            ExtraDetailScript.Instance.UpdatePowerInteractable(true);
            print("+ ENABLING LID STATE 2"); 
        }
    }

    public bool ReturnBlackCoverFlapState()
    {
        return animatorBlackFlapCover.GetBool(hashBlackFlapCover);
    }

    public void UpdatePowerOnState()
    {
        animatorBlackFlapCover.SetBool(hashPowerLever, !animatorBlackFlapCover.GetBool(hashPowerLever));
        GameManagerScript.Instance.powerOn = animatorBlackFlapCover.GetBool(hashPowerLever);
        SoundEffectManagerScript.Instance.PlaySoundFXClip(powerKnobSound, transform, 1f);
    }

    public void UpdateWindowFlapState()
    {
        animatorBlackFlapCover.SetBool(hashWindowFlap, ! animatorBlackFlapCover.GetBool(hashWindowFlap));
        if (animatorBlackFlapCover.GetBool(hashWindowFlap))
        {
            virtualCamera.ActivateCameraRotorWindow();
            WindowFlapUp?.Invoke(true);
        }
        else
        {
            virtualCamera.ActivateCameraKeyBoard();
            WindowFlapUp?.Invoke(false);
        }
        SoundEffectManagerScript.Instance.PlaySoundFXClip(windowFlapSound, transform, 1f);
        SoundEffectManagerScript.Instance.PlaySoundFXClip(windowFlapSqueakSound, transform, 1f);
    }
    private void UpdateColliderBlackCoverFlap()
    {
        // colliderBlackFlapCover.enabled = !(animatorBlackFlapCover.GetBool(hashPowerLever) || animatorBlackFlapCover.GetBool(hashWindowFlap))
        //                                 && animatorReflector.GetBool(hashReflectorHolding)
        //                                 && !animatorBatteryBox.GetBool(hashBatteryLidOpen);
        colliderBlackFlapCover.enabled = !animatorBlackFlapCover.GetBool(hashWindowFlap)
                                        && animatorReflector.GetBool(hashReflectorHolding)
                                        && !animatorBatteryBox.GetBool(hashBatteryLidOpen);
        // colliderPowerLever.enabled = !animatorBlackFlapCover.GetBool(hashBlackFlapCover);
        colliderWindowFlap.enabled = !animatorBlackFlapCover.GetBool(hashBlackFlapCover);
    }

    public bool ReturnWindowState()
    {
        return animatorBlackFlapCover.GetBool(hashWindowFlap);
    }

    /// <summary>
    /// Reflector Functions
    /// </summary>

    public void UpdateReflectorState()
    {
        animatorReflector.SetBool(hashReflectorHolding, !animatorReflector.GetBool(hashReflectorHolding));
        if (!animatorReflector.GetBool(hashReflectorHolding))
        {
            virtualCamera.ActivateCameraRotor();
            ReflectorHolding?.Invoke(false);
            SoundEffectManagerScript.Instance.PlaySoundFXClip(reflectorOpeningSound, transform, 1f);
            ExtraDetailScript.Instance.UpdateBackWall(false);
            ExtraDetailScript.Instance.UpdateReflector(false);
        }
        else
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
            ReflectorHolding?.Invoke(true);
            SoundEffectManagerScript.Instance.PlaySoundFXClip(reflectorClosingSound, transform, 1f);
            ExtraDetailScript.Instance.UpdateBackWall(true);
            ExtraDetailScript.Instance.UpdateReflector(true);
        }
        GameManagerScript.Instance.ClearRotorSelected();
    }
    public void UpdateColliderReflector()
    {
        colliderReflector.enabled = animatorBlackFlapCover.GetBool(hashBlackFlapCover);
    }
    public bool ReturnReflectorState()
    {
        return animatorReflector.GetBool(hashReflectorHolding);
    }

    /// <summary>
    /// Battery Box Function
    /// </summary>
    public void UpdateBatteryBoxState()
    {
        animatorBatteryBox.SetBool(hashBatteryLidOpen, !animatorBatteryBox.GetBool(hashBatteryLidOpen));
    }
    public void UpdateColliderBatteryBox()
    {
        colliderBatteryBox.enabled = animatorBlackFlapCover.GetBool(hashBlackFlapCover);
    }

    public bool ReturnBatteryBox()
    {
        return animatorBatteryBox.GetBool(hashBatteryLidOpen);
    }

    /// <summary>
    /// KeyBoardHolder
    /// </summary>
    public void UpdateKeyBoardHolderState()
    {
        if (virtualCamera.cameraKeyBoard.Priority <= virtualCamera.cameraOverall.Priority)
        {
            virtualCamera.ActivateCameraKeyBoard();
        }
        else
        {
            virtualCamera.ActivateCameraOverall();
        }
    }

    /// <summary>
    /// Lamp Board 
    /// </summary>
    public void UpdateLampBoardState()
    {
        if (virtualCamera.cameraLampBoard.Priority <= virtualCamera.cameraBlackCoverFlap.Priority)
        {
            virtualCamera.ActivateCameraLampBoard();
        }
        else
        {
            virtualCamera.ActivateCameraBlackCoverFlap();
        }
    }

    public void UpdateLookInsideState()
    {
        if (storyMode)
        {
            if (virtualCamera.cameraLampBoard.Priority <= virtualCamera.cameraOverall.Priority)
            {
                virtualCamera.ActivateCameraLampBoard();
            }
            else
            {
                virtualCamera.ActivateCameraKeyBoard();
            }
        }
        else
        {
            if (virtualCamera.cameraPowerToSwitchLeft.Priority <= virtualCamera.cameraBlackCoverFlap.Priority)
            {
                virtualCamera.ActivateCameraPowerToSwitchLeft();
            }
            else
            {
                virtualCamera.ActivateCameraBlackCoverFlap();
            }   
        }
    }
}
