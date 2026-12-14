
using UnityEngine;
using UnityEngine.Playables;
using Zenject;

public class CutsceneManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayableDirector playableDirector;

    [Header("Cutscenes")]
    [SerializeField] private PlayableAsset[] cutscenes;

    [Inject] private PlayerStateSwitcher playerStateSwitcher;
    [Inject] private SmileManController smileManController;

    private Animator playerAnimator;

    private void Start()
    {
        playerAnimator = playerStateSwitcher.GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        if (playableDirector != null)
            playableDirector.stopped += OnCutsceneFinished;
    }

    private void OnDisable()
    {
        if (playableDirector != null)
            playableDirector.stopped -= OnCutsceneFinished;
    }

    public bool IsPlaying =>
        playableDirector != null &&
        playableDirector.state == PlayState.Playing;

    public void PlayCutscene(string cutsceneName)
    {
        Debug.Log($"[CutsceneManager] Запрос: {cutsceneName}");

        if (playableDirector == null)
        {
            Debug.LogError("[CutsceneManager] PlayableDirector не назначен!");
            return;
        }

        if (cutscenes == null)
        {
            Debug.LogError("[CutsceneManager] Массив cutscenes равен NULL!");
            return;
        }

        foreach (PlayableAsset cutscene in cutscenes)
        {
            if (cutscene == null)
                continue;

            if (cutscene.name != cutsceneName)
                continue;

            Debug.Log($"[CutsceneManager] Найдена катсцена: {cutscene.name}");

            playerAnimator.enabled = true;
            DeactivateAll();

            playableDirector.Stop();
            playableDirector.playableAsset = cutscene;
            playableDirector.Play();

            return;
        }

        Debug.LogWarning($"[CutsceneManager] Катсцена '{cutsceneName}' не найдена!");
    }

    private void OnCutsceneFinished(PlayableDirector director)
    {
        playerAnimator.enabled = false;
        ActivateAll();

        Debug.Log("[CutsceneManager] Катсцена завершена.");
    }

    public void StopCutscene()
    {
        if (playableDirector != null)
            playableDirector.Stop();
    }

    private void DeactivateAll()
    {
        playerStateSwitcher.DeactivatePlayerControl(this);
        smileManController.DeactivateSmileMan();
    }

    private void ActivateAll()
    {
        playerStateSwitcher.ActivatePlayerControl(this);
        smileManController.ActivateSmileMan();
    }
}
