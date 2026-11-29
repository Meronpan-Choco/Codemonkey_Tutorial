using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed   = 4f;
    [SerializeField] private float rotateSpeed = 10f;

    private bool _isWalking;

    private void Update()
    {
        var inputVector2 = new Vector2(0, 0);
        if (Input.GetKey(KeyCode.W))
        {
            inputVector2.y = +1;
        }

        if (Input.GetKey(KeyCode.S))
        {
            inputVector2.y = -1;
        }

        if (Input.GetKey(KeyCode.A))
        {
            inputVector2.x = -1;
        }

        if (Input.GetKey(KeyCode.D))
        {
            inputVector2.x = +1;
        }

        inputVector2 = inputVector2.normalized;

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