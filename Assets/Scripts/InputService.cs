using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputService : IDisposable
{
    private readonly PlayerInput _playerInput;
    private readonly CharacterMover _mover;
    private readonly CharacterRotator _characterRotator;
    private readonly Jumper _jumper;

    public InputService(CharacterMover mover, CharacterRotator characterRotator, Jumper jumper)
    {
        _playerInput = new PlayerInput();
        _mover = mover;
        _characterRotator = characterRotator;
        _jumper = jumper;
    }

    public void Enable() =>
        _playerInput.Enable();

    public void Disable() =>
        _playerInput.Disable();


    public void Subscribe()
    {
        _playerInput.Enable();
        _playerInput.Player.Move.performed += Move;
        _playerInput.Player.Move.canceled += Move;

        _playerInput.Player.Look.performed += Rotate;

        _playerInput.Player.Jump.performed += Jump;
    }

    public void UnSubscribe()
    {
        _playerInput.Player.Move.performed -= Move;
        _playerInput.Player.Move.canceled -= Move;

        _playerInput.Player.Look.performed -= Rotate;

        _playerInput.Player.Jump.performed -= Jump;

        _playerInput.Disable();
    }

    private void Jump(InputAction.CallbackContext context)
    {
        _jumper.Jump();
    }

    private void Move(InputAction.CallbackContext performed)
    {
        if (performed.canceled)
        {
            _mover.SetDirection(Vector3.zero);
        }
        else
        {
            Vector2 inputDirection = performed.ReadValue<Vector2>();

            _mover.SetDirection(new Vector3(inputDirection.x, 0, inputDirection.y));
        }
    }

    private void Rotate(InputAction.CallbackContext performed)
    {
        _characterRotator.SetDirection(performed.ReadValue<Vector2>());
    }

    public void Dispose()
    {
        UnSubscribe();
        _playerInput?.Dispose();
    }
}