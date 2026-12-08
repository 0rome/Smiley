using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class SmileManPhrases : MonoBehaviour
{
    [Header("Audio settings")]
    [SerializeField] private AudioSource mainAudioSource;
    [SerializeField] private AudioClip[] audioClips;
    [SerializeField] private float timeBetweenSounds = 10f;

    private SmileManAudio smileManAudio;

    private void Start()
    {
        smileManAudio = GetComponent<SmileManAudio>();
        MakeVoiceSound().Forget();
    }

    private async UniTask MakeVoiceSound()
    {
        while (true)
        {
            await UniTask.WaitForSeconds(timeBetweenSounds);

            if (audioClips == null || audioClips.Length == 0)
                continue;

            AudioClip rand = audioClips[Random.Range(0, audioClips.Length)];

            smileManAudio.SetSpeaking(true);

            mainAudioSource.PlayOneShot(rand);

            await UniTask.WaitForSeconds(rand.length);

            smileManAudio.SetSpeaking(false);
        }
    }
}