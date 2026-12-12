using Unity.VisualScripting;
using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    [Header("Start points")]
    [SerializeField] private Transform[] playerStartPoints;
    [SerializeField] private Transform[] smileManStartPoints;

    [Inject] private PlayerController playerController;
    [Inject] private SmileManController smileManController;
    [Inject] private ScreenBlurManager screenBlurManager;

    private PlayerAnimation playerAnimation;


    private void Start()
    {
        playerAnimation = playerController.gameObject.GetComponent<PlayerAnimation>();

        StartGame();
    }

    private void StartGame()
    {
        screenBlurManager.PlayBackward(3f);

        playerAnimation.PlayerWakeUo();

        //smileManController.transform.position = GetRandomPoint(smileManStartPoints).position;
        //playerController.transform.position = GetRandomPoint(playerStartPoints).position;

        smileManController.ActivateSmileMan();
    }

    private Transform GetRandomPoint(Transform[] points)
    {
        int rand = Random.Range(0, points.Length);

        return points[rand];
    }
}
