using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class PrologueCutscene : CutsceneBase
{
    [SerializeField] private ScientistAnimation _scientistAnimation;
    [SerializeField] private Transform _scientistTransform;
    [SerializeField] private Transform _mainCameraTransform; 
    [SerializeField] private FlaskAnimation _flaskAnimation;
    [SerializeField] private Transform _rusteTransform;
    [SerializeField] private RUSTEAnimation _rusteAnimation;
    [SerializeField] private DialogueScript _prologueDS_1;
    [SerializeField] private DialogueScript _prologueDS_2;
    [SerializeField] private Image _blackImage;
    [SerializeField] private AudioManager _audioManager;

    public void StartCutscene()
    {
        CutsceneManager.Instance.StartCutscene(this);
    }

    public override IEnumerator PlayCutscene()
    {
        Vector2 ScientistTargetPosition_1 = new Vector2(-15f, -1.9375f);
        Vector2 ScientistTargetPosition_2 = new Vector2(7f, -1.9375f);
        Vector2 ScientistTargetPosition_3 = new Vector2(-1.5f, -1.9375f);
        Vector2 CameraTargetPosition = new Vector2(0f, 0f);
        Vector2 RusteTargetPosition = new Vector2(-3.59375f, -2.0625f);
        const float TwoSecondDelay = 2f;
        const float OneSecondDelay = 1f;
        const string Clean = SceneNames.Clean;

        _scientistAnimation.SetStandUpTrigger();
        yield return new WaitForSeconds(TwoSecondDelay);

        yield return StartCoroutine(ObjectMovement(_scientistTransform, ScientistTargetPosition_1, 2f));

        _scientistTransform.position = ScientistTargetPosition_2;

        yield return StartCoroutine(ObjectMovement(_mainCameraTransform, CameraTargetPosition, 3f));

        yield return new WaitForSeconds(TwoSecondDelay);

        yield return StartCoroutine(ObjectMovement(_scientistTransform, ScientistTargetPosition_3, 2f));

        DialogueManager.Instance.StartDialogue(_prologueDS_1);

        yield return new WaitUntil(() => DialogueManager.Instance.IsDialogueEnded);

        yield return new WaitForSeconds(OneSecondDelay);

        _scientistAnimation.SetClickTrigger();

        yield return new WaitForSeconds(TwoSecondDelay);

        _flaskAnimation.SetBreakTrigger();
        _audioManager.PlayFlaskBreakSound();

        yield return new WaitForSeconds(TwoSecondDelay);

        _flaskAnimation.SetDownTrigger();
        _audioManager.PlayFlaskDownSound();

        yield return new WaitForSeconds(OneSecondDelay);

        _rusteAnimation.SetFallTrigger();

        yield return StartCoroutine(ObjectMovement(_rusteTransform, RusteTargetPosition, 0.5f));

        yield return new WaitForSeconds(TwoSecondDelay);

        DialogueManager.Instance.StartDialogue(_prologueDS_2);

        yield return new WaitUntil(() => DialogueManager.Instance.IsDialogueEnded);

        yield return new WaitForSeconds(OneSecondDelay);

        yield return StartCoroutine(BlackFade());

        yield return new WaitForSeconds(OneSecondDelay);

        SceneManager.LoadScene(Clean);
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

    private IEnumerator BlackFade()
    {
        float fadeDuration = 2f;
        float elapsedTime = 0f;

        Color startColor = _blackImage.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 1f);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeDuration;
            _blackImage.color = Color.Lerp(startColor, endColor, t);

            yield return null;
        }

        _blackImage.color = endColor;
    }
}