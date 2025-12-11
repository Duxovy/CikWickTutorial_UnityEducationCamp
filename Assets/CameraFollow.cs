using System;
using DG.Tweening;
using Mono.Cecil;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.InputSystem;
public class CameraFollow : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] Vector3 cameraOffset;
    [SerializeField] float positionCameraSpeed;
    [SerializeField] float rotationCameraSpeed;
    [SerializeField] private Transform target;
    [Header("Look")]
    [SerializeField] float mouseSensivity;
    [SerializeField] private InputActionReference Look;
    [SerializeField] private InputActionReference freeLookReference;
    bool isFreeLook;
    private float xRotation=0;
    Vector3 lastCameraPosition, smoothedPosition;
    Quaternion finalRotation;
    void Start()
    {
        Cursor.lockState=CursorLockMode.Locked;
        Cursor.visible=false;
        Application.targetFrameRate = 60;
    }
    void Update()
    {
        Vector2 mouseInput=Look.action.ReadValue<Vector2>();
        float mouseX=mouseInput.x*mouseSensivity*Time.deltaTime;
        float mouseY=mouseInput.y*mouseSensivity*Time.deltaTime;
        xRotation-=mouseY;
        xRotation=Mathf.Clamp(xRotation,-90,90);
        if((isFreeLook=freeLookReference.action.IsPressed())==false)
        {
            target.Rotate(Vector3.up*mouseX);
        }
        else
        {
            transform.Rotate(Vector3.up*mouseX);
        }
    }
    void LateUpdate()
    {
        if((isFreeLook=freeLookReference.action.IsPressed())==false)
        {
            lastCameraPosition=target.TransformPoint(cameraOffset);
            finalRotation=Quaternion.Euler(xRotation,target.eulerAngles.y,0);
        }
        else
        {
            lastCameraPosition=target.position+(transform.rotation*cameraOffset);
            finalRotation=Quaternion.Euler(xRotation,transform.eulerAngles.y,0);
        }
        if(transform.position!=lastCameraPosition)
        {
            smoothedPosition=Vector3.Lerp(transform.position,lastCameraPosition,positionCameraSpeed);
        }
        if(transform.rotation!=finalRotation)
        {
            transform.localRotation=Quaternion.Slerp(transform.rotation,finalRotation,rotationCameraSpeed);
        }
        transform.position=smoothedPosition;
    }
    void OnEnable()
    {
        Look.action.Enable();
    }
    void OnDisable()
    {
        Look.action.Disable();
    }
}