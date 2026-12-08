
using UnityEngine;

public sealed class PlayerHidingState : MonoBehaviour
{
    public HidebleBase CurrentHidingPlace { get; private set; }

    public bool IsHiding => CurrentHidingPlace != null;

    public bool IsVisibleToEnemy { get; set; }

    public bool WasSeenEntering { get; private set; }

    public void StartHiding(HidebleBase hidingPlace)
    {
        if (hidingPlace == null || IsHiding)
            return;

        WasSeenEntering = IsVisibleToEnemy;
        CurrentHidingPlace = hidingPlace;
    }

    public void StopHiding()
    {
        CurrentHidingPlace = null;
        WasSeenEntering = false;
    }
}
