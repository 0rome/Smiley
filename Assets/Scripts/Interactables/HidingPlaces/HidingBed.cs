using UnityEngine;
using Zenject;

public class HidingBed : HidebleBase
{
    [SerializeField] private Transform cameraPivot;

    [Inject] private PlayerStateSwitcher playerStateSwitcher;
    [Inject] private ScreenClueManager screenClueManager;

    private Vector3 playerPreviousPosition;

    public override void HidePlayer()
    {
        MakeHideSound();

        if (!PlayerInside)
        {
            playerPreviousPosition = playerStateSwitcher.transform.position;

            playerStateSwitcher.DeactivatePlayerControl(this,true);

            playerStateSwitcher.transform.position = cameraPivot.position;
            playerStateSwitcher.transform.rotation = cameraPivot.rotation;

            screenClueManager.ShowClue("Press Space to exit the bed");

            PlayerInside = true;
        }
        else
        {
            playerStateSwitcher.transform.position = playerPreviousPosition;

            playerStateSwitcher.ActivatePlayerControl(this);

            PlayerInside = false;
        }
    }
}
