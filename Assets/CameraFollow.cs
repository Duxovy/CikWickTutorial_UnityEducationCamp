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
    [SerializeField] float cameraSpeed;
    [SerializeField] private Transform target;
    [Header("Look")]
    [SerializeField] float mouseSensivity;
    [SerializeField] private InputActionReference Look;
    private float xRotation=0;
    void Start()
    {
        Cursor.lockState=CursorLockMode.Locked;
        Cursor.visible=false;
    }
    void Update()
    {
        Vector2 mouseInput=Look.action.ReadValue<Vector2>();
        float mouseX=mouseInput.x*mouseSensivity*Time.deltaTime;
        float mouseY=mouseInput.y*mouseSensivity*Time.deltaTime;
        xRotation-=mouseY;
        xRotation=Mathf.Clamp(xRotation,-90,90);
        target.Rotate(Vector3.up*mouseX);
    }
    void LateUpdate()
    {
        Vector3 lastCameraPosition=target.TransformPoint(cameraOffset);
        Vector3 smoothedPosition=Vector3.Lerp(transform.position,lastCameraPosition,cameraSpeed);
        transform.localRotation=Quaternion.Euler(xRotation,target.eulerAngles.y,0);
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
