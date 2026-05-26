using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private Vector2 _inputDirection;
    private float _moveSpeed = 4f;

    public Vector2 InputDirection => _inputDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        HandleMovementInput();
        Reflection();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void HandleMovementInput()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        _inputDirection = new Vector2(moveX, moveY).normalized;
    }

    private void Reflection()
    {
        if (_inputDirection.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (_inputDirection.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private void Move()
    {
        _rigidbody.linearVelocity = _inputDirection * _moveSpeed;
    }

    private void OnDisable()
    {
        _rigidbody.linearVelocity = Vector2.zero;
    }
}
