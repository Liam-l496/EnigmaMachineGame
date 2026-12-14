using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LampTestingScript : MonoBehaviour
{

    public static LampTestingScript Instance;
    public Interactable interactable;
    public BulbScript bulbEquipped;
    private bool bulbTurnedOn = false;

    [Header("Story Mode Variable")]
    public int numberOfTries = 0;
    public bool brokenBulbTested = false;

    // Start is called before the first frame update

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        interactable = GetComponent<Interactable>();

    }

    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
    }

    void LateUpdate()
    {
        if (bulbEquipped) print($"{bulbEquipped} && {!PlayerPickUpScript.Instance.inAnimation} && {!bulbTurnedOn}");
        if (bulbEquipped && !PlayerPickUpScript.Instance.inAnimation && !bulbTurnedOn)
        {
            print("TESTING LIGHT ON");
            bulbEquipped.lightOn = true;
            bulbEquipped.UpdateMaterial();
            bulbTurnedOn = true;
        }
    }

    public void ClickedWithBulb(BulbScript bulb)
    {
        // BulbScript bulb = PlayerPickUpScript.Instance.heldObject.GetComponent<BulbScript>();

        print("BULB: " + bulb.name + "|" +
        "HELD TRANSFORM: " + PlayerPickUpScript.Instance.heldObject?.transform.name + "|" +
        "HELD OBJECT: " + PlayerPickUpScript.Instance.heldObject + "|" +
        "HELD TRANSFORM: " + PlayerPickUpScript.Instance.transform.name + "|" +
        "ANIMATION: " + PlayerPickUpScript.Instance.inAnimation);


        if (bulbEquipped) return;
        print("PUTTING BULB INTO POSITION");
        PlayerPickUpScript.Instance.UpdateEndPosition(transform);
        bulbEquipped = bulb;
        numberOfTries++;
        brokenBulbTested = bulb.broken;
    }

    public void DeactivateLampTestingScript()
    {
        bulbEquipped.lightOn = false;
        bulbEquipped.UpdateMaterial();
        bulbTurnedOn = false;
        bulbEquipped = null;
    }
}
