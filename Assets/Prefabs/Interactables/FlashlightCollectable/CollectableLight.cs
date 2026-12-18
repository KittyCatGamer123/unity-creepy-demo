using UnityEngine;

public class CollectableLight : Interactable
{
    [SerializeField] private GameObject DarkRoomBlockage;
    
    public void CollectLight()
    {
        Flashlight.Instance.SetCollectedStatus(true);
        DarkRoomBlockage.SetActive(false);
        gameObject.SetActive(false);
    }
}
