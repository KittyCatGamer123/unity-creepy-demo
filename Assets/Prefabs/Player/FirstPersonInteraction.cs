using System;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private const KeyCode InteractKey = KeyCode.E;
    
    public float Reach = 4f;
    private Interactable currentInteractable;
    
    private CinemachineCamera playerCamera;

    private void Start()
    {
        playerCamera = GetComponentInChildren<CinemachineCamera>();
    }

    void Update()
    {
        CheckInteraction();
        if (Input.GetKeyDown(InteractKey) && currentInteractable != null)
        {
            currentInteractable.Interaction();
        }
    }

    void CheckInteraction()
    {
        RaycastHit hit;
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out hit, Reach))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                Interactable newInteractable = hit.collider.GetComponent<Interactable>();

                if (currentInteractable && newInteractable != currentInteractable)
                {
                    currentInteractable.DisableOutline();
                }
                
                if (newInteractable.enabled)
                {
                    currentInteractable = newInteractable;
                    currentInteractable.EnableOutline();
                    HUDManager.Instance.EnableInteractionText(currentInteractable.message);
                }
                else DisableInteraction();
            }
            else DisableInteraction();
        }
        else DisableInteraction();
    }

    void DisableInteraction()
    {
        HUDManager.Instance.DisableInteractionText();
        if (currentInteractable)
        {
            currentInteractable.DisableOutline();
            currentInteractable = null;
        }
    }
}