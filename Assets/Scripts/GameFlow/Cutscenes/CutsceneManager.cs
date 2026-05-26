using System.Collections;
using UnityEngine;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance;

    [SerializeField] private CameraZoom _cameraZoom;

    private bool _isCutscenePlaying = false;
    
    public CameraZoom CameraZoom => _cameraZoom;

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

    public void StartCutscene(CutsceneBase cutscene)
    {
        if (_isCutscenePlaying)
            return;

        _isCutscenePlaying = true;

        StartCoroutine(PlayCutscene(cutscene));
    }

    public void EndCutscene()
    {
        _isCutscenePlaying = false;
    }

    private IEnumerator PlayCutscene(CutsceneBase cutscene)
    {
        yield return cutscene.PlayCutscene();
        
        EndCutscene();
    }
}
