using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// A simple first-person controller: WASD to walk, mouse to look,
// Shift to run, Space to jump, Esc to free the mouse.
//
// Setup:
//   1. GameObject > Create Empty, name it "Player", put it on the ground at y = 1.
//   2. Add Component > Character Controller (height 1.8, radius 0.4).
//   3. Add Component > FirstPersonController.
//   4. Drag the Main Camera onto Player so it's a child, and set its
//      position to (0, 0.7, 0) and rotation to (0, 0, 0).
//   5. Drag the Main Camera into "Camera Transform".
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;          // the Main Camera (a child of this object)

    [Header("Movement")]
    public float walkSpeed = 5f;               // metres per second
    public float runSpeed = 9f;                // with Shift held
    public float jumpHeight = 1.2f;            // metres
    public float gravity = -20f;               // stronger than real gravity feels better in games

    [Header("Looking")]
    public float mouseSensitivity = 0.15f;     // how fast the view turns
    public float maxLookAngle = 85f;           // how far up or down you can look

    CharacterController controller;            // cached once in Awake
    float verticalVelocity;                    // current up/down speed (for jumping and falling)
    float pitch;                               // current up/down look angle

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Start()
    {
        LockCursor(true);
    }

    void Update()
    {
        // Esc frees the mouse; clicking locks it again
        if (KeyPressed_Escape()) LockCursor(false);
        if (MouseClicked()) LockCursor(true);

        Look();
        Move();
    }

    // ---------------- Looking ----------------
    void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 mouse = MouseDelta() * mouseSensitivity;

        // Left/right turns the whole body
        transform.Rotate(0f, mouse.x, 0f);

        // Up/down tilts only the camera, limited so you can't flip over
        pitch = Mathf.Clamp(pitch - mouse.y, -maxLookAngle, maxLookAngle);
        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    // ---------------- Moving ----------------
    void Move()
    {
        Vector2 input = MoveInput();                                  // x = left/right, y = forward/back
        float speed = RunHeld() ? runSpeed : walkSpeed;

        // Direction relative to where the player is facing
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        if (move.sqrMagnitude > 1f) move.Normalize();                // diagonal isn't faster

        // Gravity and jumping
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -2f;       // keep it pressed onto the ground
            if (JumpPressed())
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);   // speed needed to reach jumpHeight
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * speed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    // ---------------- Input ----------------
    // Works with the new Input System (Unity 6 default) and the old Input Manager.

#if ENABLE_INPUT_SYSTEM
    Vector2 MoveInput()
    {
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        float y = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
        return new Vector2(x, y);
    }
    Vector2 MouseDelta()        { return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero; }
    bool RunHeld()              { return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed; }
    bool JumpPressed()          { return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame; }
    bool KeyPressed_Escape()    { return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame; }
    bool MouseClicked()         { return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame; }
#else
    Vector2 MoveInput()         { return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); }
    Vector2 MouseDelta()        { return new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 10f; }
    bool RunHeld()              { return Input.GetKey(KeyCode.LeftShift); }
    bool JumpPressed()          { return Input.GetKeyDown(KeyCode.Space); }
    bool KeyPressed_Escape()    { return Input.GetKeyDown(KeyCode.Escape); }
    bool MouseClicked()         { return Input.GetMouseButtonDown(0); }
#endif
}
