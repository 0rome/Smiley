using UnityEngine;
using Zenject;

public class HidingBed : HidebleBase
{
    [SerializeField] private Transform cameraPivot;

    [Inject] private PlayerStateSwitcher playerStateSwitcher;
    [Inject] private ScreenClueManager screenClueManager;

    private bool isPlayerInside;
    private Vector3 playerPreviousPosition;


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isPlayerInside)
        {
            HidePlayer();
        }
    }

    public override void HidePlayer()
    {
        if (!isPlayerInside)
        {
            playerPreviousPosition = playerStateSwitcher.transform.position;

            playerStateSwitcher.DeactivatePlayerControl(this,true);

            playerStateSwitcher.transform.position = cameraPivot.position;
            playerStateSwitcher.transform.rotation = cameraPivot.rotation;

            screenClueManager.ShowClue("Press Space to exit the bed");

            isPlayerInside = true;
        }
        else
        {
            playerStateSwitcher.transform.position = playerPreviousPosition;

            playerStateSwitcher.ActivatePlayerControl(this);

            isPlayerInside = false;
        }
    }
}
