using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class BossCutscene : CutsceneBase
{
    private static readonly int Off = Animator.StringToHash("off");
    private static readonly int Open = Animator.StringToHash("open");
    private static readonly int BootUp = Animator.StringToHash("bootUp");

    [SerializeField] private Animator _etsuAnimator;
    [SerializeField] private Animator _liftAnimator;
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private CameraFollow _cameraFollow;
    [SerializeField] private Transform _mainCameraTransform;
    [SerializeField] private Image _blackImage;
    [SerializeField] private DialogueScript _ds;

    private int _actionCount = 0;

    private void Start()
    {
        CutsceneManager.Instance.StartCutscene(this);
        Socket.OnSocketOff += OnSocketOffTriggered;
    }

    public override IEnumerator PlayCutscene()
    {
        Vector2 CameraTargetPosition_1 = new Vector2(0f, 8f);

        const float TwoSecondDelay = 2f;
        const float OneSecondDelay = 1f;

        const string Prologue = SceneNames.Prologue;

        yield return StartCoroutine(BlackFade(1f, 0f));

        _etsuAnimator.SetTrigger(Off);

        yield return new WaitForSeconds(OneSecondDelay);

        _liftAnimator.SetTrigger(Open);

        yield return new WaitForSeconds(OneSecondDelay);

        _playerMovement.enabled = false;
        _cameraFollow.enabled = false;

        yield return StartCoroutine(ObjectMovement(_mainCameraTransform, CameraTargetPosition_1, 1f));

        _etsuAnimator.SetTrigger(BootUp);

        yield return new WaitForSeconds(TwoSecondDelay);
        yield return new WaitForSeconds(OneSecondDelay);

        yield return StartCoroutine(ObjectMovement(_mainCameraTransform, _playerTransform.position, 1f));

        _playerMovement.enabled = true;
        _cameraFollow.enabled = true;

        yield return new WaitForSeconds(OneSecondDelay);

        DialogueManager.Instance.StartDialogue(_ds);

        yield return StartCoroutine(WaitForActionEvent(6));

        SceneManager.LoadScene(Prologue);
    }

    private void OnSocketOffTriggered()
    {
        _actionCount++;
    }

    private IEnumerator WaitForActionEvent(int requiredActionCount)
    {
        // Ожидаем, пока событие не будет вызвано 6 раз
        yield return new WaitUntil(() => _actionCount >= requiredActionCount);
    }

    private IEnumerator ObjectMovement(Transform transform, Vector2 targetPosition, float duration)
    {
        float MoveDuration = duration;
        float elapsedTime = 0f;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);

        while (elapsedTime < MoveDuration)
        {
            float t = elapsedTime / MoveDuration;
            t = Mathf.SmoothStep(0, 1, t);

            transform.position = Vector3.Lerp(startPosition, endPosition, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPosition;
    }

    private IEnumerator BlackFade(float startAlpha, float targetAlpha)
    {
        float fadeDuration = 2f;
        float elapsedTime = 0f;

        Color color = _blackImage.color;
        Color startColor = new Color(color.r, color.g, color.b, startAlpha);
        Color endColor = new Color(color.r, color.g, color.b, targetAlpha);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeDuration;
            _blackImage.color = Color.Lerp(startColor, endColor, t);

            yield return null;
        }

        _blackImage.color = endColor;
    }

    private void OnDestroy()
    {
        Socket.OnSocketOff -= OnSocketOffTriggered;
    }
}