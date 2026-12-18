using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class CorridorTeleporter : MonoBehaviour
{
    /// <summary>
    /// Teleports the player by an offset, so that it maintains other positions (like X or Y) to allow for
    /// seemless teleportation between the likes of an infinite corridor.
    /// </summary>
    [SerializeField] private Vector3 TeleportOffset; 
        
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CharacterController controller = other.GetComponent<CharacterController>();
            
            Vector3 oldPosition = other.gameObject.transform.position;
            Vector3 newPosition = oldPosition + TeleportOffset;
            
            // Controller movement overrides any teleports so it must be toggled off and on
            controller.enabled = false;
            other.gameObject.transform.position = newPosition;
            print("Teleported to " + newPosition.ToString());
            controller.enabled = true;
        }
    }
}
