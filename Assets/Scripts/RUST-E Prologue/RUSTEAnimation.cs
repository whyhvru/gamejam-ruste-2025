using UnityEngine;

public class RUSTEAnimation : MonoBehaviour
{
    private static readonly int Fall = Animator.StringToHash("fall");

    private Animator _animator;

    private void Awake() 
    {
        _animator = GetComponent<Animator>();
    }

    public void SetFallTrigger()
    {
        _animator.SetTrigger(Fall);
    }
}