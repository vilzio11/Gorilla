using GorillaKit;
using UnityEngine;
using UnityEngine.InputSystem;
using GorillaLocomotion;
using UnityEngine.XR;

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
        Move();
        Jump();
        Turn();
        Ray();
    }

    private void Move()
    {
        moveDirection.x = Keyboard.current.dKey.isPressed ? 1 : Keyboard.current.aKey.isPressed ? -1 : 0;
        moveDirection.z = Keyboard.current.wKey.isPressed ? 1 : Keyboard.current.sKey.isPressed ? -1 : 0;
        moveDirection = cam.transform.TransformDirection(moveDirection);

        moveDirection.y = 0;
        moveDirection.Normalize();

        moveSpeed = Keyboard.current.leftShiftKey.isPressed ? runSpeed : walkSpeed;
        
        rb.MovePosition(rb.position + moveDirection * (moveSpeed * Time.deltaTime));
    }

    private void Jump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.velocity = new Vector3(rb.velocity.x, jumpForce, rb.velocity.z);
        }
    }

    private void Turn()
    {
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

    private void Ray()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Physics.Raycast(cam.ScreenPointToRay(Mouse.current.position.ReadValue()), out RaycastHit hit, 100f))
            {
                Trigger trigger = hit.collider.GetComponent<Trigger>();
                if (trigger) trigger.Enter(gorillaPlayer.leftHandTransform.GetComponent<Collider>());
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (Physics.Raycast(cam.ScreenPointToRay(Mouse.current.position.ReadValue()), out RaycastHit hit, 100f))
            {
                Trigger trigger = hit.collider.GetComponent<Trigger>();
                if (trigger) trigger.Exit(gorillaPlayer.leftHandTransform.GetComponent<Collider>());
            }
        }
        
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (Physics.Raycast(cam.ScreenPointToRay(Mouse.current.position.ReadValue()), out RaycastHit hit, 100f))
            {
                Trigger trigger = hit.collider.GetComponent<Trigger>();
                if (trigger) trigger.Enter(gorillaPlayer.rightHandTransform.GetComponent<Collider>());
            }
        }
        
        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            if (Physics.Raycast(cam.ScreenPointToRay(Mouse.current.position.ReadValue()), out RaycastHit hit, 100f))
            {
                Trigger trigger = hit.collider.GetComponent<Trigger>();
                if (trigger) trigger.Exit(gorillaPlayer.rightHandTransform.GetComponent<Collider>());
            }
        }
    }
}

    