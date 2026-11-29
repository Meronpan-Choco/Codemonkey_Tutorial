using UnityEngine;

public class GameInput : MonoBehaviour
{
    private PlayerInputActions _playerInputActions;

    private void Awake()
    {
        _playerInputActions = new PlayerInputActions();
        _playerInputActions.Player.Enable();
    }

    public Vector2 GetMovementVectorNormalized()
    {
        var inputVector2 = _playerInputActions.Player.Move.ReadValue<Vector2>();

        inputVector2 = inputVector2.normalized;

        return inputVector2;
    }
}