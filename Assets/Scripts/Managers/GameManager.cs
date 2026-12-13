using TMPro.Examples;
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

    private PlayerAnimation playerAnimation;


    private void Start()
    {
        playerAnimation = playerController.gameObject.GetComponent<PlayerAnimation>();

        StartFirstDay();
    }
    public void StartNextDay()
    {
        Debug.Log("Start next day");

        screenBlurManager.PlayBackward(3f);


        int randNum = GetRandomNum(playerStartPoints);

        smileManController.transform.position = smileManStartPoints[randNum].position;
        playerController.transform.position = playerStartPoints[randNum].position;

        smileManController.ResetSmileMan();

        playerAnimation.PlayerWakeUo();

        cameraController.ReturnToPlayerCamera();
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
