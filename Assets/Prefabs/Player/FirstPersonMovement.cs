using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonMovement : MonoBehaviour
{
    [Header("Control Options")]
    [SerializeField] public bool CanMove = true;
    [SerializeField] public float MovementSpeed = 1.5f;
    [SerializeField] public float Sensitivity = 0.5f;
    [SerializeField] public float VerticalLimit = 80.0f;

    [Header("References")]
    [SerializeField] CinemachineCamera playerCamera;
    [SerializeField] CharacterController characterController;
    
    [Header("Jump Options")]
    [SerializeField] private float JumpHeight = 2f;
    [SerializeField] private float Gravity = -9.81f;

    private float verticalVelocity;
    
    private float verticalRotation;

    void Update()
    {
        if (CanMove)
        {
            Movement();
            LookRotation();
        }
    }

    private void Movement()
    {
        float vSpeed = Input.GetAxis("Vertical") * MovementSpeed;
        float hSpeed = Input.GetAxis("Horizontal") * MovementSpeed;
        Vector3 plrSpeed = new Vector3(hSpeed, 0, vSpeed); 
        plrSpeed = transform.rotation * plrSpeed;

        if (characterController.isGrounded)
        {
            verticalVelocity = -2f;
            if (Input.GetKeyDown(KeyCode.Space))
            {
                verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
            }
        }
        
        verticalVelocity += Gravity * Time.deltaTime;
        plrSpeed.y = verticalVelocity;
        
        characterController.Move(plrSpeed * Time.deltaTime);
    }

    private void LookRotation()
    {
        float mouseXrot = Input.GetAxis("Mouse X") * Sensitivity;
        transform.Rotate(0, mouseXrot, 0);

        verticalRotation -= Input.GetAxis("Mouse Y") * Sensitivity;
        verticalRotation = Math.Clamp(verticalRotation, -VerticalLimit, VerticalLimit);
        playerCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0, 0);
    }
}
