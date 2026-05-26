using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [SerializeField] private TextMeshProUGUI _text;

    private DialogueLine[] _dialogueLines;
    private int _index;
    private bool _dialogueStarted;
    private bool _dialogueEnded;

    private float _textSpeed = 0.05f;

    public bool IsDialogueActive => _dialogueStarted;
    public bool IsDialogueEnded => _dialogueEnded;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartDialogue(DialogueScript dialogueScript)
    {
        _dialogueLines = dialogueScript.dialogueLines;
        _dialogueStarted = true;
        _dialogueEnded = false;
        _index = 0;
        _text.text = string.Empty;
        StartCoroutine(TypeLine());
    }

    private void Update()
    {
        if (!_dialogueStarted) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (_text.text == (_dialogueLines[_index].speaker + ": " + _dialogueLines[_index].line))
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                _text.text = (_dialogueLines[_index].speaker + ": " + _dialogueLines[_index].line);
            }
        }
    }

    private IEnumerator TypeLine()
    {
        _text.text = _dialogueLines[_index].speaker + ": ";

        foreach (char c in _dialogueLines[_index].line.ToCharArray())
        {
            _text.text += c;
            yield return new WaitForSeconds(_textSpeed);
        }
    }

    private void NextLine()
    {
        if (_index < _dialogueLines.Length - 1)
        {
            _index++;
            _text.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            _text.text = string.Empty;
            _dialogueStarted = false;
            _dialogueEnded = true;
        }
    }
}
