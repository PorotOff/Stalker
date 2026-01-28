using UnityEngine;
using UnityEngine.InputSystem;

public class InputService : MonoBehaviour
{
    private InputSystem _inputSystem;
    
    public Vector2 LookDelta { get; private set; }
    public Vector2 MovementInput { get; private set; }

    private void Awake()
    {
        _inputSystem = new InputSystem();        
        _inputSystem.Game.Enable();
    }

    private void OnEnable()
    {
        _inputSystem.Game.Look.performed += OnLook;
        _inputSystem.Game.Look.canceled += OnLookCanceled;

        _inputSystem.Game.Walk.performed += OnWalk;
        _inputSystem.Game.Walk.canceled += OnWalkCanceled;
    }

    private void OnDisable()
    {
        _inputSystem.Game.Look.performed -= OnLook;
        _inputSystem.Game.Look.canceled -= OnLookCanceled;
        
        _inputSystem.Game.Walk.performed -= OnWalk;
        _inputSystem.Game.Walk.canceled -= OnWalkCanceled;
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        LookDelta = context.ReadValue<Vector2>();
    }

    private void OnLookCanceled(InputAction.CallbackContext context)
    {
        LookDelta = Vector2.zero;
    }

    private void OnWalk(InputAction.CallbackContext context)
    {
        MovementInput = context.ReadValue<Vector2>();
    }

    private void OnWalkCanceled(InputAction.CallbackContext context)
    {
        MovementInput = Vector2.zero;
    }
}