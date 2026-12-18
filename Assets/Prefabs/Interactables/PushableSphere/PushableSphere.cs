using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PushableSphere : Interactable
{
    private Rigidbody rb;

    [SerializeField] private Transform player;
    [SerializeField] private float pushForce = 5f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void PushObject()
    {
        Vector3 pushDirection = player.forward;
        pushDirection.y = 0f;
        pushDirection.Normalize();

        rb.AddForce(pushDirection * pushForce, ForceMode.Impulse);
    }
}
