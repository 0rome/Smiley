using UnityEngine;

public abstract class InteractableBase : MonoBehaviour, IInteractable
{   
    [Header("Name")]
    [SerializeField] private string interactableName = "Default name";
    public string InteractableName => interactableName;

    public virtual void OnLookEnter(){}

    public virtual void OnLookExit(){}

    public abstract void Interact();
}
