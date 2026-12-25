using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMouvement : MonoBehaviour
{


    InputAction moveAction;
    InputAction jumpAction;
    Rigidbody rb;


    public float maxSpeed = 10f;
    public float speed = 2f;

    public float jumppHeight = 20f;

    public float playerMaxLinearVelocity = 100f;

    public int isGround = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody>();
        isGround = 1;

        // Player limits

        rb.maxLinearVelocity = playerMaxLinearVelocity;

    }

    // Update is called once per frame
    void Update()
    {
    }

    void FixedUpdate()
    {


        //PLAYER MOVE
        Vector2 moveValue = moveAction.ReadValue<Vector2>();

        float moveX = moveValue.x * speed;
        float moveZ = moveValue.y * speed;

        Debug.Log(rb.linearVelocity);

        // Direction force 
        if (moveX > 0)
        {
            rb.AddRelativeForce(moveX, 0f, 0f);
        } else if (moveX < 0)
        {
            rb.AddRelativeForce(moveX, 0f, 0f);
        }

        if (moveZ > 0)
        {
            rb.AddRelativeForce(0f, 0f, moveZ);
        } else if (moveZ < 0)
        {
            rb.AddRelativeForce(0f, 0f, moveZ);
        }

        // Max Velocity
        if (rb.linearVelocity.x < maxSpeed)
        {
            rb.AddRelativeForce(moveX, 0f, 0f);
        }
        else if (rb.linearVelocity.x > -maxSpeed)
        {
            rb.AddRelativeForce(moveX, 0f, 0f);
        }

        if (rb.linearVelocity.z < maxSpeed )
        {
            rb.AddRelativeForce(0f, 0f, moveZ);
        }
        else if (rb.linearVelocity.z > -maxSpeed )
        {
            rb.AddRelativeForce(0f, 0f, moveZ);
        }


        // PLAYER JUMP
        if (jumpAction.IsPressed() && isGround == 1)
        {
            rb.AddForce(Vector3.up * jumppHeight);
            isGround = 0;
        }


    }



    // Detects if you hit the ground
    public void HitGroundCheck() { 
        
           
    
    
    
    }








}
