using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Transform camPos;
    private CharacterController control;

    public Vector3 movementDirections;
    public float speed, jumpForce, gravity, fallingGravityMultiplier = 15;
    public float crouchScale = 1f;
    private float x, y;
    private float previousHeight;
    private bool jumpPressed, jumpOccured, crouchPressed, crouching;

    // Start is called before the first frame update
    void Start()
    {
        control = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
        HandleMovement();
    }

    void HandleInput()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
        jumpPressed = Input.GetButton("Jump");
        crouchPressed = Input.GetButton("Crouch");
    }

    void HandleMovement()
    {
        // Normalizes ground-level input, multiplies that by the speed, then applies our previous movementDirections.y
        movementDirections = new Vector3(x, 0, y).normalized * speed + new Vector3(0, movementDirections.y, 0);
        HandleRotation();

        if (control.isGrounded && movementDirections.y <= 0)
        {
            jumpOccured = false;
            movementDirections.y = -1f;

            if (jumpPressed)
            {
                movementDirections.y = jumpForce;
                jumpOccured = true;
            }
        }

        if (jumpOccured && Falling())
            movementDirections.y -= gravity * Time.deltaTime * fallingGravityMultiplier;
        else
            movementDirections.y -= gravity * Time.deltaTime;

        if(crouchPressed)
            StartCrouching();
        else
            Uncrouch();

        movementDirections = transform.TransformDirection(movementDirections);
        control.Move(movementDirections * Time.deltaTime);
    }

    void HandleRotation()
    {
        Vector3 angles = transform.rotation.eulerAngles;
        angles = new Vector3(angles.x, camPos.transform.rotation.eulerAngles.y, angles.z);
        transform.rotation = Quaternion.Euler(angles);
    }

    bool Falling()
    {
        bool falling = false;
        if(previousHeight > transform.position.y)
            falling = true;

        previousHeight = transform.position.y;

        return falling;
    }

    void StartCrouching()
    {
        if (crouching) return;
        control.height -= crouchScale;
        transform.position -= new Vector3(0, crouchScale / 2, 0);
        crouching = true;
    }
    
    void Uncrouch()
    {
        if (!crouching) return;
        Vector3 hit = new Vector3(transform.position.x, transform.position.y + control.height / 2, transform.position.z);
        if (!Physics.Raycast(hit, transform.TransformDirection(Vector3.up), (control.height + crouchScale) / 2))
        {
            control.height += crouchScale;
            transform.position += new Vector3(0, crouchScale / 2, 0);
            crouching = false;
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.gameObject.GetComponent<Rigidbody>();
        if(rb != null && rb.isKinematic == false)
        {
            rb.AddForce(movementDirections);
        }
    }
}
