using UnityEngine;

public class SmileManAnimationAudio : MonoBehaviour
{
    [Header("AudioSources")]
    [SerializeField] private AudioSource mainAudioSource;
    [SerializeField] private AudioSource smileManAudioSource;
    [SerializeField] private AudioSource playerAudioSource;

    public void PlaySmileManSound(AudioClip clip)
    {
        smileManAudioSource.PlayOneShot(clip);
    }
    public void PlayPlayerSound(AudioClip clip)
    {
        playerAudioSource.PlayOneShot(clip);
    }
    public void PlayMainSound(AudioClip clip)
    {
        mainAudioSource.PlayOneShot(clip);
    }
}
