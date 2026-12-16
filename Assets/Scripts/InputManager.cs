using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;

    public static PlayerInput playerInput;

    public Vector2 moveInput {get; private set;}
    public bool jumpInput {get; private set;}
    public bool jumpReleasedInput {get; private set;}
    public bool pauseInput {get; private set;}
    public bool unpauseInput {get; private set;}

    private InputAction moveInputAction;
    private InputAction jumpInputAction;
    private InputAction pauseInputAction;
    private InputAction unpauseInputAction;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }

        playerInput = GetComponent<PlayerInput>();

        moveInputAction = playerInput.actions["Move"];
        jumpInputAction = playerInput.actions["Jump"];
        pauseInputAction = playerInput.actions["Pause"];
        unpauseInputAction = playerInput.actions["Unpause"];
    }

    private void Update()
    {
        moveInput = moveInputAction.ReadValue<Vector2>();
        jumpInput = jumpInputAction.WasPressedThisFrame();
        jumpReleasedInput = jumpInputAction.WasReleasedThisFrame();
        pauseInput = pauseInputAction.WasPressedThisFrame();
        unpauseInput = unpauseInputAction.WasPressedThisFrame();
    }
}
