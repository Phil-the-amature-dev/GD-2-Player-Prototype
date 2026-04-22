using UnityEngine;
using UnityEngine.LightTransport;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Runtime.CompilerServices;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float jumpForce;
    [SerializeField] private Event jump;
    [SerializeField] private float speed;
    [SerializeField] private float rotateStrenght;
    [SerializeField] private float pointFrequency;
    [SerializeField] private float pointFieldCount;
    public bool inField = false;
    private Rigidbody rb;
    private Vector2 moveInput;
    private Vector2 rotateInput;
    private float timeStamp;

    private bool jumpCall = false;

    public float getPointFrequency => pointFrequency;
    public float getPointFieldCount => pointFieldCount;
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeStamp = Time.time;
        if (TryGetComponent<Rigidbody>(out Rigidbody component  ))
        {
            rb = component;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Jump()
    {
        jumpCall = true;
    }



    public void OnPlayerMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnPlaterRotate(InputAction.CallbackContext context)
    {
        rotateInput = context.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.AddForce(moveInput.x * speed, 0, 0, ForceMode.Acceleration);
        rb.AddTorque(0,0, moveInput.y * rotateStrenght, ForceMode.Acceleration);

        if (jumpCall)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpCall = false;
        }
    }

   
}
