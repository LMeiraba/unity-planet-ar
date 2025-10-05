using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotation_controller : MonoBehaviour
{
    [Header("Auto Rotation Settings")]
    public Vector3 RotationVector = new Vector3(0, 20f, 0); // Auto Y-axis rotation

    [Header("Manual Rotation Settings")]
    public float swipeRotationSpeed = 0.2f; // Drag/swipe sensitivity
    public bool clampVerticalRotation = true;
    public float minVerticalAngle = -90f;
    public float maxVerticalAngle = 90f;

    private bool isInteracting = false;
    private Vector2 lastInputPosition;

    private float currentXRotation = 0f;

    void Update()
    {
        // === TOUCH INPUT ===
        if (Application.isMobilePlatform && Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    isInteracting = true;
                    lastInputPosition = touch.position;
                    break;

                case TouchPhase.Moved:
                    Vector2 deltaTouch = touch.position - lastInputPosition;
                    lastInputPosition = touch.position;

                    RotateGlobe(deltaTouch.x, deltaTouch.y);
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    isInteracting = false;
                    break;
            }
        }
        // === MOUSE INPUT ===
        else if (!Application.isMobilePlatform)
        {
            if (Input.GetMouseButtonDown(0))
            {
                isInteracting = true;
                lastInputPosition = Input.mousePosition;
            }
            else if (Input.GetMouseButton(0))
            {
                Vector2 currentMousePos = Input.mousePosition;
                Vector2 deltaMouse = currentMousePos - lastInputPosition;
                lastInputPosition = currentMousePos;

                RotateGlobe(deltaMouse.x, deltaMouse.y);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isInteracting = false;
            }
        }

        // === AUTO ROTATION ===
        if (!isInteracting)
        {
            transform.Rotate(RotationVector * Time.deltaTime, Space.World);
        }
    }

    // === ROTATION LOGIC ===
    private void RotateGlobe(float deltaX, float deltaY)
    {
        float horizontalRotation = -deltaX * swipeRotationSpeed;
        float verticalRotation = deltaY * swipeRotationSpeed;

        // Rotate around the Y-axis (global)
        transform.Rotate(Vector3.up, horizontalRotation, Space.World);

        // Rotate around the X-axis (local)
        if (clampVerticalRotation)
        {
            currentXRotation += verticalRotation;
            currentXRotation = Mathf.Clamp(currentXRotation, minVerticalAngle, maxVerticalAngle);

            Vector3 currentEuler = transform.localEulerAngles;
            currentEuler.x = currentXRotation;
            transform.localEulerAngles = new Vector3(currentXRotation, transform.localEulerAngles.y, 0f);
        }
        else
        {
            transform.Rotate(Vector3.right, verticalRotation, Space.Self);
        }
    }
}
