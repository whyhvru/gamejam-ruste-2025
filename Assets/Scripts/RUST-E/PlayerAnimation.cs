using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private static readonly int Horizontal = Animator.StringToHash("horizontal");
    private static readonly int Vertical = Animator.StringToHash("vertical");
    private static readonly int IsMoving = Animator.StringToHash("isMoving");

    private Animator _animator;
    private PlayerMovement _playerMovement;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        Vector2 inputDirection = _playerMovement.InputDirection;

        _animator.SetFloat(Horizontal, Mathf.Abs(inputDirection.x));
        _animator.SetFloat(Vertical, inputDirection.y);
        _animator.SetBool(IsMoving, inputDirection.magnitude > 0);
    }
}
