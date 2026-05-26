using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource _musicAS;
    [SerializeField] private AudioSource _humAS;
    [SerializeField] private AudioSource _FlaskBreakAS;
    [SerializeField] private AudioSource _FlaskDownAS;

    public void PlayFlaskBreakSound()
    {
        _FlaskBreakAS.Play();
    }

    public void PlayFlaskDownSound()
    {
        _FlaskDownAS.Play();
    }
}