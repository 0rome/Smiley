using UnityEngine;
using Zenject;

public class SmileManAudio : MonoBehaviour
{
    [SerializeField] private AudioSource mainAudioSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] lookAroundClips;
    [SerializeField] private AudioClip[] walkingBreathClips;
    [SerializeField] private AudioClip[] runningBreathClips;
    [SerializeField] private AudioClip[] chargeClips;

    [Inject] private SmileManController smileManController;

    private SmileManState _previousState;
    private bool _isSpeaking;

    private void Update()
    {
        CheckStateChanges();
    }

    private void CheckStateChanges()
    {
        var currentState = smileManController.smileManState;

        if (currentState == _previousState) return;

        _previousState = currentState;

        switch (currentState)
        {
            case SmileManState.Patrolling:
                PlayRandomClip(walkingBreathClips, true);
                break;

            case SmileManState.ChasingPlayer:
                PlayRandomChargeClip();
                PlayRandomClip(runningBreathClips, true);
                break;

            case SmileManState.LookingAround:
                PlayRandomClip(lookAroundClips, false);
                break;

            default:
                mainAudioSource.Stop();
                break;
        }
    }

    public void SetSpeaking(bool isSpeaking)
    {
        _isSpeaking = isSpeaking;

        if (_isSpeaking)
        {
            mainAudioSource.Stop();
        }
        else
        {
            ResumeBreathing();
        }
    }

    private void ResumeBreathing()
    {
        if (_isSpeaking) return;

        switch (smileManController.smileManState)
        {
            case SmileManState.Patrolling:
                PlayRandomClip(walkingBreathClips, true);
                break;

            case SmileManState.ChasingPlayer:
                PlayRandomClip(runningBreathClips, true);
                break;
        }
    }

    private void PlayRandomClip(AudioClip[] clips, bool isLoop)
    {
        if (_isSpeaking || clips == null || clips.Length == 0)
            return;

        mainAudioSource.clip = clips[Random.Range(0, clips.Length)];
        mainAudioSource.loop = isLoop;
        mainAudioSource.Play();
    }

    private void PlayRandomChargeClip()
    {
        if (chargeClips == null || chargeClips.Length == 0)
            return;

        AudioClip clip = chargeClips[Random.Range(0, chargeClips.Length)];

        mainAudioSource.PlayOneShot(clip);
    }
}