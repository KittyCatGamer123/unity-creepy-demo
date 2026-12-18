using System;
using TMPro;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;
    private void Awake() => Instance = this;
    private void Start() => DisableInteractionText();

    [SerializeField] private TMP_Text interactionText;

    
    public void EnableInteractionText(string text)
    {
        interactionText.text = $"{text}";
        interactionText.gameObject.SetActive(true);
    }

    public void DisableInteractionText()
    {
        interactionText.gameObject.SetActive(false);
    }
}
