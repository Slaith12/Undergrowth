using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Computer : MonoBehaviour
{
    private Camera mainCamera;
    private BoxCollider computerCollider;

    public event Action OnComputerClick;

    private void Awake()
    {
        mainCamera = Camera.main;
        computerCollider = GetComponentInChildren<BoxCollider>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // If the left mouse button was pressed 
        if (Pointer.current != null & Pointer.current.press.wasPressedThisFrame)
        {
            // Check if pointer is over UI element 
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(Pointer.current.deviceId))
            {
                return;
            }

            Vector2 screenPosition = Pointer.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(screenPosition);
            RaycastHit hit; 

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider == computerCollider)
                {
                    Debug.Log("Computer pressed!");
                    OnComputerClick?.Invoke();
                }
            }
        }
    }
}
