using System;
using UnityEngine;

public class DoorInteractable : Interactable
{
    [Header("Behaviour")] 
    [SerializeField] private Transform door;
    [SerializeField] private float speed = 5.0f;

    [Header("Opened")] 
    [SerializeField] private Vector3 openPosition;
    [SerializeField] private Quaternion openRotation = new Quaternion(0f, 0f, 0f, 1f);
    
    [Header("Closed")] 
    [SerializeField] private Vector3 closePosition;
    [SerializeField] private Quaternion closeRotation = new Quaternion(0f, 0f, 0f, 1f);

    public bool isOpened { get; private set; }

    private void Start()
    {
        isOpened = false;
        door.localPosition = closePosition;
        door.localRotation = closeRotation;
    }

    private void Update()
    {
        Vector3 position = isOpened ? openPosition : closePosition;
        Quaternion rotation = isOpened ? openRotation : closeRotation;

        // Linearly move the door's state by Speed
        door.localPosition = Vector3.Lerp(door.localPosition, position, speed * Time.deltaTime);
        door.localRotation = Quaternion.Lerp(door.localRotation, rotation, speed * Time.deltaTime);
    }

    public void OpenDoorInteraction()
    {
        isOpened = true;
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            isOpened = false;
    }
}
