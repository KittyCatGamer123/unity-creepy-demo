using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Floater : MonoBehaviour
{
    public float waterDrag = 3f;
    public float waterAngularDrag = 1f;

    public float airDrag = 0f;
    public float airAngularDrag = 0.05f;

    public float floatForce = 15f;
    public float waterHeight = 0f;

    [SerializeField] private Rigidbody rb;
    private bool underwater;

    private void FixedUpdate()
    {
        float diff = transform.position.y - waterHeight;
        if (diff < 0)
        {
            rb.AddForceAtPosition(Vector3.up * floatForce * Mathf.Abs(diff), transform.position, ForceMode.Force);

            if (!underwater)
            {
                underwater = true;
                SwitchState(true);
            }
        }
        else if (underwater)
        {
            underwater = false;
            SwitchState(false);
        }
    }

    private void SwitchState(bool isUnderwater)
    {
        rb.linearDamping = isUnderwater ? waterDrag : airDrag;
        rb.angularDamping = isUnderwater ? waterAngularDrag : airAngularDrag;
    }
}
