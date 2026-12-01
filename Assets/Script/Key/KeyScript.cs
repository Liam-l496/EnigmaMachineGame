using TMPro;
using UnityEngine;

public class KeyScript : MonoBehaviour
{
    Animator animator;
    int isPressingHash;

    [Header("Key Details")]
    [SerializeField] string keyPress;
    public bool mousePressingKey = false;

    private bool pressing = false;

    [Header("TextBox")]
    [SerializeField] TextMeshPro keyText;

    [Header("Lamp Bulb")]
    [SerializeField] TextMeshPro LightBulbText;
    public Material blackMaterial;
    public Material lightMaterial;
    [SerializeField] GameObject lampBulbPlane;
    private Renderer lampBulbRenderer;
    private bool lightOn = false;
    public bool lightOnGameManager = false;
    private bool blackFlapUp = false;
    [SerializeField] BulbScript lightBulbScript;

    [Header("Sound")]
    [SerializeField] AudioClip pressingSound;
    [SerializeField] AudioClip releasingSound;

    [Header("Story Mode Variable")]
    public bool storyModeHeldDownLock= false;


    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        isPressingHash = Animator.StringToHash("isPressing");
        keyText.text = keyPress.ToUpper();
        LightBulbText.text = keyPress.ToUpper();
        lampBulbRenderer = lampBulbPlane.GetComponent<Renderer>();
    }   

    // Update is called once per frame
    void Update()
    {
        // If the mouse left hold was let go, then let boolean be false
        if (mousePressingKey && Input.GetMouseButtonUp(0))
        {
            MouseButtonUp();
        }
    }


    void LateUpdate()
    {
        bool keyInput = Input.GetKey(keyPress.ToLower());
        if (keyInput || mousePressingKey)
        {
            Pressing();
            if (!pressing)
            {
                KeyInputManagerScript.Instance.KeyPress(keyPress);
                // SoundEffectManagerScript.Instance.PlaySoundFXClip(pressingSound, transform, 1f);
            }
            pressing = true;
        }
        else if (pressing)
        {
            if (storyModeHeldDownLock) return;
            Releasing();
            KeyInputManagerScript.Instance.KeyRelease(keyPress);
            // SoundEffectManagerScript.Instance.PlaySoundFXClip(releasingSound, transform, 1f);
            pressing = false;
        }
        
    }

    public void Pressing()
    {
        animator.SetBool(isPressingHash, true);
    }

    public void Releasing()
    {
        animator.SetBool(isPressingHash, false);
    }

    public void MouseButtonDown()
    {
        mousePressingKey = true;
    }
    public void MouseButtonUp()
    {
        mousePressingKey = false;
    }

    public void SetBulbBrokenState(bool newState)
    {
        lightBulbScript.broken = newState;
    }

    public void LampOn()
    {   if (!GameManagerScript.Instance.powerOn || lightBulbScript.broken) return;
        if (!AnimationHandlerScript.Instance.ReturnBlackCoverFlapState())LampOnPlane();
        LampOnBulb();
    }


    public void LampOff()
    {
        LampOffPlane();
        LampOffBulb();
    }


    // public void LampSwitch()
    // {
    //     if (!GameManagerScript.Instance.powerOn)
    //     // If power off
    //     {
    //         if (lightOn)
    //         // If light is on when power off, then turn it off
    //         {
    //             LampOffPlane();
    //             LampOffBulb();
    //         }
    //         return;
    //     }
    //         // if key pressed while power on
    //     if (!lightOn)
    //     {
    //         // if black flap is down, then light up plane
    //         if (!blackFlapUp) LampOnPlane();
    //         LampOnBulb();
    //     }
    //     // if nothing pressed
    //     if (lightOn)
    //     {
    //         // If light still on, then turn it off
    //         LampOffPlane();
    //         LampOffBulb();
    //     }
    // }

    public void LampOnPlane()
    {
        lampBulbRenderer.material = lightMaterial;
        lightOn = true;
    }

    public void LampOffPlane()
    {
        lampBulbRenderer.material = blackMaterial;
        lightOn = false;
    }
    
    public void LampOnBulb()
    {
        lightBulbScript.LightOn();
    }
    public void LampOffBulb()
    {
        lightBulbScript.LightOff();
    }

    public void UpdateFlapUpState(bool flapUp)
    {
        blackFlapUp = flapUp;
        // lampBulbPlane.SetActive(!flapUp);
    }


    private void OnEnable()
    {
        AnimationHandlerScript.BlackCoverFlapUp += UpdateFlapUpState;
    }

    private void OnDisable()
    {
        AnimationHandlerScript.BlackCoverFlapUp -= UpdateFlapUpState;
    }
}
