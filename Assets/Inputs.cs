using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting.InputSystem;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR.Haptics;
public class Inputs : MonoBehaviour
{
    [Header("Movement Speed")]
    [SerializeField] float movementSpeed;
    [Header("Jump Force")]
    [SerializeField] float jumpForce;
    Rigidbody rigidbody;
    PlayerInput playerInput;
    PlayerInputs playerInputs;
    void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.freezeRotation = true;
        playerInput = GetComponent<PlayerInput>();
        playerInputs = new PlayerInputs();
        playerInputs.Player.Enable();
        playerInputs.Player.Jump.performed += Jump;
    }
    void FixedUpdate()
    {
        Vector2 inputVector = playerInputs.Player.Movement.ReadValue<Vector2>();
        rigidbody.AddForce(new Vector3(inputVector.x, 0, inputVector.y)*movementSpeed, ForceMode.Impulse);
    }
    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, 0f, rigidbody.linearVelocity.z);
            rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    void OnDisable()
    {
        playerInputs.Player.Jump.performed -= Jump;
        playerInputs.Player.Disable();
        playerInputs.Dispose();
    }
}