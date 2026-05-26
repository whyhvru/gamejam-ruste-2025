using UnityEngine;
using System.Collections;

public enum BossState
{
    BulletPattern,
    Resting
}

public class ETSUController : MonoBehaviour
{
    [SerializeField] private GameObject _areaEffector;

    [Header("State Settings")]
    [SerializeField] private Animator _animator;
    [SerializeField] private BossState _currentState;
    [SerializeField] private float _restDuration = 5f;

    private float _stateTimer;
    private float _timeSinceLastAttack;

    void Start()
    {
        ChangeState(BossState.Resting, 10f); // Начинаем с BulletPattern на 10 секунд
    }

    void Update()
    {
        switch (_currentState)
        {
            case BossState.BulletPattern:
                PerformBulletAttack();
                break;
            case BossState.Resting:
                Rest();
                break;
        }
    }

    private void ChangeState(BossState newState, float duration = 0)
    {
        // Если состояние не изменилось, ничего не делаем
        if (_currentState == newState) return;

        _currentState = newState;
        _stateTimer = duration;
        _timeSinceLastAttack = 0f; // Сбросим таймер для следующей атаки

        // Если смена состояния на отдых, сбрасываем таймер на отдых
        if (newState == BossState.Resting)
        {
            _animator.SetBool("isTired", true);
            _areaEffector.SetActive(false);
        }
        else
        {
            _animator.SetBool("isTired", false);
            _areaEffector.SetActive(true);
        }
    }

    void PerformBulletAttack()
    {
        // Уменьшаем общий таймер состояния
        _stateTimer -= Time.deltaTime;

        // Если время на состояние завершилось, меняем состояние на отдых
        if (_stateTimer <= 0)
        {
            ChangeState(BossState.Resting, _restDuration);
        }
    }

    void Rest()
    {
        _stateTimer -= Time.deltaTime;

        if (_stateTimer <= 0)
        {
            // После отдыха меняем состояние на новую атаку пулями
            ChangeState(BossState.BulletPattern, 10f); // Возвращаемся к атаке пулями на 10 секунд
        }
    }
}
