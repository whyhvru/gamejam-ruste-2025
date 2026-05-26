using UnityEngine;

public class FlaskAnimation : MonoBehaviour
{
    private static readonly int Break = Animator.StringToHash("break");
    private static readonly int Down = Animator.StringToHash("down");

    private Animator _animator;

    private void Awake() 
    {
        _animator = GetComponent<Animator>();
    }

    public void SetBreakTrigger()
    {
        _animator.SetTrigger(Break);
    }

    public void SetDownTrigger()
    {
        _animator.SetTrigger(Down);
    }
}