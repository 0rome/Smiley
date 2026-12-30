
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;
using System.Threading;

public sealed class MusicAndJumpscares : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource mainIdleMusic;
    [SerializeField] private AudioSource mainChaseMusic;
    [SerializeField] private AudioSource jumpscareAudioSource;

    [Header("Chase Music")]
    [SerializeField] private AudioClip[] chasingMusic;

    [Header("Catch Sounds")]
    [SerializeField] private AudioClip[] catchSounds;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 1f;

    [Inject] private SmileManController smileManController;

    private float idleVolume;
    private float chaseVolume;

    private SmileManStateType previousState;
    private CancellationTokenSource transitionCts;

    private bool isInitialized;

    private void Start()
    {
        idleVolume = mainIdleMusic.volume;
        chaseVolume = mainChaseMusic.volume;

        mainIdleMusic.volume = idleVolume;
        mainChaseMusic.volume = 0f;

        if (!mainIdleMusic.isPlaying)
            mainIdleMusic.Play();

        mainChaseMusic.Stop();

        previousState = smileManController.smileManState;
        isInitialized = true;

        if (previousState == SmileManStateType.ChasingPlayer)
            SwitchMusic(true);
    }

    private void Update()
    {
        if (!isInitialized)
            return;

        CheckStateChanges();
    }
    
    public void PlayCatchSound()
    {
        if (catchSounds == null || catchSounds.Length == 0)
            return;

        AudioClip clip = catchSounds[
            Random.Range(0, catchSounds.Length)
        ];

        jumpscareAudioSource.PlayOneShot(clip);
    }

    private void CheckStateChanges()
    {
        var currentState = smileManController.smileManState;

        if (currentState == previousState)
            return;

        previousState = currentState;

        SwitchMusic(currentState == SmileManStateType.ChasingPlayer);
    }

    private void SwitchMusic(bool isChasing)
    {
        transitionCts?.Cancel();
        transitionCts?.Dispose();

        transitionCts = new CancellationTokenSource();

        if (isChasing)
        {
            PlayRandomClip(chasingMusic);

            if (!mainChaseMusic.isPlaying)
                mainChaseMusic.Play();
        }
        else
        {
            if (isChasing)
            {
                // Chase Music запускается как раньше.
            }
            else
            {
                if (mainIdleMusic.isPlaying == false)
                    mainIdleMusic.UnPause();
            }
        }

        CrossfadeAsync(
            isChasing,
            transitionCts.Token
        ).Forget();
    }

    private void PlayRandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0)
            return;

        mainChaseMusic.clip =
            clips[Random.Range(0, clips.Length)];
    }

    private async UniTask CrossfadeAsync(
        bool isChasing,
        CancellationToken token)
    {
        float startIdle = mainIdleMusic.volume;
        float startChase = mainChaseMusic.volume;

        float targetIdle = isChasing ? 0f : idleVolume;
        float targetChase = isChasing ? chaseVolume : 0f;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            token.ThrowIfCancellationRequested();

            elapsed += Time.deltaTime;

            float t = fadeDuration > 0f
                ? Mathf.Clamp01(elapsed / fadeDuration)
                : 1f;

            mainIdleMusic.volume =
                Mathf.Lerp(startIdle, targetIdle, t);

            mainChaseMusic.volume =
                Mathf.Lerp(startChase, targetChase, t);

            await UniTask.Yield(
                PlayerLoopTiming.Update,
                cancellationToken: token
            );
        }

        mainIdleMusic.volume = targetIdle;
        mainChaseMusic.volume = targetChase;

        if (isChasing)
            mainIdleMusic.Pause();
        else
            mainChaseMusic.Stop();
    }

    private void OnDestroy()
    {
        transitionCts?.Cancel();
        transitionCts?.Dispose();
    }
}
