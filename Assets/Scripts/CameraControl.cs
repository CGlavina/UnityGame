using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    InputAction lookAction;

    public Camera playerCamera;


    void Start()
    {
        
        lookAction = InputSystem.actions.FindAction("Look");
        
    }

    // Update is called once per frame
    void Update()
    {

        Vector2 look2d = lookAction.ReadValue<Vector2>();

        float mouseX = look2d.x;
        float mouseY = look2d.y * -1;

        transform.Rotate(0f, mouseX, 0f);
        playerCamera.transform.Rotate(mouseY, 0f, 0f);




    }
}
