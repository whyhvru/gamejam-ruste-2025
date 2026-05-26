using UnityEngine;

public class ScientistAnimation : MonoBehaviour
{
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int Standup = Animator.StringToHash("standup");
    private static readonly int IsSitting = Animator.StringToHash("isSitting");
    private static readonly int Click = Animator.StringToHash("click");

    private Animator _animator;
    private Vector3 _previousPosition;
    private bool _isWalking;

    private void Awake() 
    {
        _animator = GetComponent<Animator>();
        _previousPosition = transform.position;
    }

    private void Update()
    {
        if (transform.position != _previousPosition)
        {
            if (!_isWalking)
            {
                _isWalking = true;
                _animator.SetBool("isWalking", true);
            }
        }
        else
        {
            if (_isWalking)
            {
                _isWalking = false;
                _animator.SetBool("isWalking", false);
            }
        }

        _previousPosition = transform.position;
    }

    public void SetStandUpTrigger()
    {
        _animator.SetTrigger(Standup);
        _animator.SetBool(IsSitting, false);
    }

    public void SetClickTrigger()
    {
        _animator.SetTrigger(Click);
    }
}