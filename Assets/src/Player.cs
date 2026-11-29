using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float     moveSpeed   = 4f;
    [SerializeField] private float     rotateSpeed = 10f;
    [SerializeField] private GameInput gameInput;

    private bool _isWalking;

    private void Update()
    {
        var inputVector2  = gameInput.GetMovementVectorNormalized();
        var moveDirection = new Vector3(inputVector2.x, 0f, inputVector2.y);
        transform.position += moveDirection * (moveSpeed * Time.deltaTime);

        _isWalking        = moveDirection != Vector3.zero;
        transform.forward = Vector3.Slerp(transform.forward, moveDirection, Time.deltaTime * rotateSpeed);
    }

    public bool IsWalking()
    {
        return _isWalking;
    }
}