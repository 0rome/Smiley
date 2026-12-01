using UnityEngine;

public sealed class PlayerHidingState : MonoBehaviour
{
    public HidebleBase CurrentHidingPlace { get; private set; }

    public bool IsHiding => CurrentHidingPlace != null;

    public bool IsVisibleToEnemy { get; set; }

    public void StartHiding(HidebleBase hidingPlace)
    {
        CurrentHidingPlace = hidingPlace;
    }

    public void StopHiding()
    {
        CurrentHidingPlace = null;
    }
}