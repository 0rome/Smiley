
using UnityEngine;
using UnityEngine.Playables;

public class CutsceneManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayableDirector playableDirector;

    [Header("Cutscenes")]
    [SerializeField] private PlayableAsset[] cutscenes;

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

            Debug.Log($"[CutsceneManager] Проверяю: {cutscene.name}");

            if (cutscene.name != cutsceneName)
                continue;

            Debug.Log($"[CutsceneManager] Найдена катсцена: {cutscene.name}");

            playableDirector.Stop();
            playableDirector.playableAsset = cutscene;
            playableDirector.Play();

            Debug.Log(
                $"[CutsceneManager] Play вызван. Состояние Director: {playableDirector.state}"
            );

            return;
        }

        Debug.LogWarning(
            $"[CutsceneManager] Катсцена '{cutsceneName}' не найдена!"
        );
    }


    public void StopCutscene()
    {
        if (playableDirector != null)
            playableDirector.Stop();
    }
}
