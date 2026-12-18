using System;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    private const KeyCode FlashlightKey = KeyCode.F;
    public static Flashlight Instance;
    
    public bool LightOn = false;
    public bool FlashlightAquired = true;

    [SerializeField] private GameObject flashlightModel;
    [SerializeField] private Light flashlightLight; // Spot Light coming out of the flashlight
    [SerializeField] private Light baseLight;   // Light connected to the tip of the flashlight
    [SerializeField] private AudioSource flashlightAudio;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetCollectedStatus(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(FlashlightKey) )
        {
            ToggleLight();
        }
    }

    private void ToggleLight()
    {
        if (FlashlightAquired)
        {
            SetLightStatus(!LightOn);
            flashlightAudio.Play();
        }
        else
        {
            SetLightStatus(false);
        }
    }

    public void SetCollectedStatus(bool collected)
    {
        FlashlightAquired = collected;
        flashlightModel.SetActive(collected);
        SetLightStatus(collected);
    }

    public void SetLightStatus(bool on)
    {
        LightOn = on;
        baseLight.enabled = LightOn;
        flashlightLight.enabled = LightOn;
    }
}
