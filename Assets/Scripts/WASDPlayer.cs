using UnityEngine;
using UnityEngine.InputSystem;
using GorillaLocomotion;

public class WasdPlayer : MonoBehaviour
{
    public Player gorillaPlayer;
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float jumpForce = 5f;
    public float turnSens = 0.5f;

    private Rigidbody rb;
    private Camera cam;
    private Vector3 moveDirection;
    private Vector3 turnDirection;
    private float moveSpeed;

    private void Start()
    {
        rb = gorillaPlayer.GetComponent<Rigidbody>();
        cam = Camera.main;
    }

    private void Update()
    {
        moveDirection.x = Keyboard.current.dKey.isPressed ? 1 : Keyboard.current.aKey.isPressed ? -1 : 0;
        moveDirection.z = Keyboard.current.wKey.isPressed ? 1 : Keyboard.current.sKey.isPressed ? -1 : 0;
        moveDirection = cam.transform.TransformDirection(moveDirection);

        moveDirection.y = 0;
        moveDirection.Normalize();

        moveSpeed = Keyboard.current.leftShiftKey.isPressed ? runSpeed : walkSpeed;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.velocity = new Vector3(rb.velocity.x, jumpForce, rb.velocity.z);
        }

        rb.MovePosition(rb.position + moveDirection * (moveSpeed * Time.deltaTime));

        if (Mouse.current.rightButton.isPressed)
        {
            float mouseX = Mouse.current.delta.x.ReadValue() * turnSens;
            float mouseY = Mouse.current.delta.y.ReadValue() * turnSens;

            turnDirection.x -= mouseY;
            turnDirection.y += mouseX;
            turnDirection.x = Mathf.Clamp(turnDirection.x, -90f, 90f);

            gorillaPlayer.transform.localRotation = Quaternion.Euler(turnDirection);
        }
    }
}