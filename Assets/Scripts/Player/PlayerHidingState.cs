using UnityEngine;

public sealed class PlayerHidingState : MonoBehaviour
{
    public HidebleBase CurrentHidingPlace { get; private set; }

    public bool IsHiding => CurrentHidingPlace != null;

    public bool IsVisibleToEnemy { get; set; }

    public bool WasSeenEntering { get; private set; }

    public void StartHiding(HidebleBase hidingPlace)
    {
        CurrentHidingPlace = hidingPlace;
        WasSeenEntering = IsVisibleToEnemy;
    }

    public void StopHiding()
    {
        CurrentHidingPlace = null;
        WasSeenEntering = false;
    }
}