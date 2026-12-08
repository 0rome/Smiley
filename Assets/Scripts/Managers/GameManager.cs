using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    [Inject] private SmileManController smileManController;
    [Inject] private PlayerController playerController;

    public void CatchPlayer()
    {

    }
}
