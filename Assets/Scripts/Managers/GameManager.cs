using Cysharp.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CameraController cameraController;

    [Header("Start points")]
    [SerializeField] private Transform[] playerStartPoints;
    [SerializeField] private Transform[] smileManStartPoints;

    [Inject] private PlayerController playerController;
    [Inject] private SmileManController smileManController;
    [Inject] private ScreenBlurManager screenBlurManager;
    [Inject] private CutsceneManager cutsceneManager;
    [Inject] private PlayerHidingState playerHidingState;

    private PlayerAnimation playerAnimation;


    private void Start()
    {
        playerAnimation = playerController.gameObject.GetComponent<PlayerAnimation>();

        StartFirstDay();
    }
    public void StartNextDay()
    {
        StartNextDayAsync().Forget();
    }
    private async UniTask StartNextDayAsync()
    {
        Debug.Log("Start next day");

        // 2. Если игрок был пойман в укрытии — принудительно выводим его из состояния пряток
        if (playerHidingState != null && playerHidingState.CurrentHidingPlace != null)
        {
            playerHidingState.CurrentHidingPlace.ForceResetHiding();
        }
        else if (playerHidingState != null)
        {
            playerHidingState.StopHiding();
        }

        // Что то запустить тут 

        screenBlurManager.PlayBackward(3f);

        //smileManController.gameObject.SetActive(false);

        int randNum = GetRandomNum(playerStartPoints);

        smileManController.Movement.SnapToPoint(smileManStartPoints[randNum]
);
        playerController.transform.position = playerStartPoints[randNum].position;

        smileManController.ResetSmileMan();
        smileManController.Perception.SetDetectionEnabled(false);

        playerAnimation.PlayerWakeUo();

        cameraController.ReturnToPlayerCamera();

        await UniTask.WaitForSeconds(1f);

        //smileManController.gameObject.SetActive(true);
        smileManController.Perception.SetDetectionEnabled(true);
    }
    private void StartFirstDay()
    {
        cutsceneManager.PlayCutscene("FirstWake_Cutscene");
    }

    private int GetRandomNum(Transform[] points)
    {
       return Random.Range(0, points.Length);
    }
}
