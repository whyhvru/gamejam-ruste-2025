using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private PrologueCutscene _prologueCutscene;
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _quitButton;

    private void Start()
    {
        AddButtonListener(_playButton, Play);
        AddButtonListener(_settingsButton, Settings);
        AddButtonListener(_quitButton, Quit);
    }

    private void AddButtonListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
        {
            button.onClick.AddListener(action);
        }
    }

    private void Play()
    {
        _prologueCutscene.StartCutscene();
        Destroy(gameObject);
    }

    private void Settings()
    {
    }

    private void Quit()
    {
        Application.Quit();
    }
}