using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using JetBrains.Annotations;
using Unity.VisualScripting.InputSystem;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR.Haptics;
public class Inputs : MonoBehaviour
{
    [Header("Movement Speed")]
    [SerializeField] float normalSpeed,sprintSpeed,velocitySide, velocityBack;
    [Header("Jump")]
    [SerializeField] float jumpForce;
    [SerializeField] int jumpCount;
    Rigidbody rigidbody;
    PlayerInput playerInput;
    PlayerInputs playerInputs;
    [Header("Speed")]
    [SerializeField] float currentSpeed;
    [SerializeField] float normalMaxSpeed, sprintMaxSpeed;
    [SerializeField] private InputActionReference sprintReference;
    bool isSprinting;
    int backupJumpCount;
    void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.freezeRotation = true;
        playerInput = GetComponent<PlayerInput>();
        playerInputs = new PlayerInputs();
        playerInputs.Player.Enable();
        playerInputs.Player.Jump.performed += Jump;
        backupJumpCount = jumpCount;
    }
    void FixedUpdate()
    {
        Vector2 inputMovementVector = playerInputs.Player.Movement.ReadValue<Vector2>();
        Vector3 forwardMove = transform.forward * inputMovementVector.y;
        Vector3 sideMove = transform.right * inputMovementVector.x * velocitySide;
        if(inputMovementVector.y>0)
        {
            Vector3 forceDirection = sideMove + forwardMove;
            if(isSprinting==true)
            {
                rigidbody.AddForce(forceDirection * sprintSpeed, ForceMode.Impulse);
                currentSpeed = rigidbody.linearVelocity.magnitude;
                currentSpeed = Mathf.Round(currentSpeed * 100) / 100;
                if (currentSpeed > sprintMaxSpeed)
                {
                    rigidbody.linearVelocity = rigidbody.linearVelocity.normalized * sprintMaxSpeed;
                }
            }
            else
            {
                rigidbody.AddForce(forceDirection * normalSpeed, ForceMode.Impulse);
                currentSpeed = rigidbody.linearVelocity.magnitude;
                currentSpeed = Mathf.Round(currentSpeed * 100) / 100;
            }
        }
        else
        {
            Vector3 forceDirection = sideMove + forwardMove*velocityBack;
            if(isSprinting==true)
            {
                rigidbody.AddForce(forceDirection * sprintSpeed, ForceMode.Impulse);
                currentSpeed = rigidbody.linearVelocity.magnitude;
                currentSpeed = Mathf.Round(currentSpeed * 100) / 100;
                if (currentSpeed > normalMaxSpeed)
                {
                    rigidbody.linearVelocity = rigidbody.linearVelocity.normalized * normalMaxSpeed;
                }
            }
            else
            {
                rigidbody.AddForce(forceDirection * normalSpeed, ForceMode.Impulse);
                currentSpeed = rigidbody.linearVelocity.magnitude;
                currentSpeed = Mathf.Round(currentSpeed * 100) / 100;
            }
        }
        
    }
    void Update()
    {
        isSprinting=sprintReference.action.IsPressed();
    }
    LayerMask layerMask = -1;
    bool IsGrounded()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, Mathf.Infinity, layerMask))
        {
            if (hit.distance <1f)
            {
                jumpCount = backupJumpCount;
                return true;
            }
        }
    return false;
    }
    public void Jump(InputAction.CallbackContext jumpContext)
    {
        if (IsGrounded() == true || jumpCount > 0)
        {
            if (jumpContext.performed)
            {
                rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, 0f, rigidbody.linearVelocity.z);
                rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        jumpCount--;
        }
    }
    void OnDisable()
    {
        playerInputs.Player.Jump.performed -= Jump;
        playerInputs.Player.Disable();
        playerInputs.Dispose();
    }
}